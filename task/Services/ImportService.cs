using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Task.Application.DTO.Import;
using Task.Domain.Entities;
using Task.Domain.ValueObjects;
using Task.Infrastructure.Data;

namespace task.Services
{
    public class ImportService : BackgroundService
    {
        private readonly ILogger<ImportService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ImportService(
            ILogger<ImportService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ImportService запущен.");

            // Выполняем первоначальный импорт сразу после запуска
            await ImportDataAsync(stoppingToken);

            // Затем запускаем периодический импорт ежедневно в 02:00 MSK
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Рассчитываем время до следующего запуска в 02:00 MSK
                    var delay = CalculateDelayUntilNextImport();
                    _logger.LogInformation($"Следующий импорт запланирован через {delay.TotalHours:F1} часов (в 02:00 MSK)");
                    
                    await System.Threading.Tasks.Task.Delay(delay, stoppingToken);
                    await ImportDataAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при выполнении периодического импорта");
                    // Ждем 5 минут перед следующей попыткой в случае ошибки
                    await System.Threading.Tasks.Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }

            _logger.LogInformation("ImportService остановлен.");
        }

        private TimeSpan CalculateDelayUntilNextImport()
        {
            var now = DateTime.Now;
            
            // Создаем время следующего импорта: сегодня в 02:00 MSK
            var nextImport = new DateTime(now.Year, now.Month, now.Day, 2, 0, 0, DateTimeKind.Local);
            
            // Если сейчас уже после 02:00, планируем на завтра
            if (now >= nextImport)
            {
                nextImport = nextImport.AddDays(1);
            }
            
            return nextImport - now;
        }

        private async System.Threading.Tasks.Task ImportDataAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Начало импорта данных...");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Загружаем данные из файла
                var offices = await LoadOfficesFromFileAsync(cancellationToken);

                if (offices == null || !offices.Any())
                {
                    _logger.LogWarning("Не удалось загрузить данные из файла");
                    return;
                }

                // Очищаем существующие данные
                await ClearExistingDataAsync(dbContext);

                // Сохраняем новые данные
                await SaveOfficesAsync(dbContext, offices);

                _logger.LogInformation($"Импорт завершен успешно. Загружено {offices.Count} офисов.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при импорте данных");
                throw;
            }
        }

        private async Task<List<OfficeImportDto>?> LoadOfficesFromFileAsync(CancellationToken cancellationToken)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", "terminals.json");

                if (!File.Exists(filePath))
                {
                    _logger.LogWarning($"Файл не найден: {filePath}");
                    return null;
                }

                var json = await File.ReadAllTextAsync(filePath, cancellationToken);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // Десериализуем корневой объект с массивом городов
                var root = JsonSerializer.Deserialize<TerminalsRootDto>(json, options);

                if (root?.City == null)
                {
                    _logger.LogWarning("Не удалось десериализовать данные или city отсутствует");
                    _logger.LogDebug($"JSON начало: {json.Substring(0, Math.Min(100, json.Length))}...");
                    return null;
                }

                _logger.LogInformation($"Успешно десериализовано {root.City.Count} городов");

                // Преобразуем данные из формата файла в наш DTO
                var offices = new List<OfficeImportDto>();
                int totalTerminals = 0;

                foreach (var city in root.City)
                {
                    if (city.Terminals?.Terminal == null)
                    {
                        _logger.LogDebug($"Город {city.Name} не содержит терминалов");
                        continue;
                    }

                    _logger.LogDebug($"Город {city.Name} содержит {city.Terminals.Terminal.Count} терминалов");
                    totalTerminals += city.Terminals.Terminal.Count;

                    foreach (var terminal in city.Terminals.Terminal)
                    {
                        var office = new OfficeImportDto
                        {
                            Code = terminal.Id,
                            CityCode = city.CityID ?? 0,
                            Uuid = terminal.Id,
                            Type = terminal.IsOffice ? "office" : "terminal",
                            CountryCode = "RU",
                            Coordinates = new CoordinatesImportDto
                            {
                                Latitude = ParseDouble(terminal.Latitude),
                                Longitude = ParseDouble(terminal.Longitude)
                            },
                            Address = new AddressImportDto
                            {
                                City = city.Name,
                                Street = terminal.Address,
                                HouseNumber = terminal.Address
                            },
                            WorkTime = GetWorkTimeString(terminal.Worktables),
                            Phones = GetPhones(terminal.Phones, terminal.MainPhone)
                        };

                        offices.Add(office);
                    }
                }

                _logger.LogInformation($"Всего обработано {offices.Count} офисов из {totalTerminals} терминалов");
                return offices;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении файла terminals.json");
                return null;
            }
        }

        private double ParseDouble(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            if (double.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var result))
                return result;

            return 0;
        }

        private string GetWorkTimeString(WorktablesDto? worktables)
        {
            if (worktables == null || worktables.Worktable == null || !worktables.Worktable.Any())
                return "Не указано";

            var worktable = worktables.Worktable.FirstOrDefault();
            if (worktable == null)
                return "Не указано";

            return worktable.Timetable ?? "Не указано";
        }

        private List<PhoneImportDto> GetPhones(List<PhoneItemDto>? phones, string? mainPhone)
        {
            var result = new List<PhoneImportDto>();

            if (phones != null)
            {
                foreach (var phone in phones)
                {
                    if (!string.IsNullOrEmpty(phone.Number))
                    {
                        result.Add(new PhoneImportDto
                        {
                            Number = phone.Number.Trim(),
                            Description = phone.Type
                        });
                    }
                }
            }

            // Добавляем основной телефон, если он есть и еще не добавлен
            if (!string.IsNullOrEmpty(mainPhone))
            {
                var mainPhoneNumber = mainPhone.Trim();
                if (!result.Any(p => p.Number == mainPhoneNumber))
                {
                    result.Add(new PhoneImportDto
                    {
                        Number = mainPhoneNumber,
                        Description = "основной"
                    });
                }
            }

            return result;
        }

        private async System.Threading.Tasks.Task ClearExistingDataAsync(AppDbContext dbContext)
        {
            // Удаляем телефоны
            var phones = await dbContext.Phones.ToListAsync();
            dbContext.Phones.RemoveRange(phones);

            // Удаляем офисы
            var offices = await dbContext.Offices.ToListAsync();
            dbContext.Offices.RemoveRange(offices);

            await dbContext.SaveChangesAsync();
        }

        private async System.Threading.Tasks.Task SaveOfficesAsync(AppDbContext dbContext, List<OfficeImportDto> officeDtos)
        {
            var offices = new List<Office>();
            int successCount = 0;
            int errorCount = 0;

            foreach (var dto in officeDtos)
            {
                try
                {
                    // Валидация обязательных полей
                    if (string.IsNullOrEmpty(dto.Code))
                    {
                        _logger.LogWarning("Пропущена запись с пустым Code");
                        errorCount++;
                        continue;
                    }

                    // Обрезаем строки, если они слишком длинные
                    var addressStreet = dto.Address?.Street;
                    if (addressStreet != null && addressStreet.Length > 500)
                    {
                        addressStreet = addressStreet.Substring(0, 500);
                        _logger.LogDebug($"Обрезано поле AddressStreet для записи {dto.Code}");
                    }

                    var addressHouseNumber = dto.Address?.HouseNumber;
                    if (addressHouseNumber != null && addressHouseNumber.Length > 100)
                    {
                        addressHouseNumber = addressHouseNumber.Substring(0, 100);
                        _logger.LogDebug($"Обрезано поле AddressHouseNumber для записи {dto.Code}");
                    }

                    var workTime = dto.WorkTime ?? "Не указано";
                    if (workTime.Length > 1000)
                    {
                        workTime = workTime.Substring(0, 1000);
                        _logger.LogDebug($"Обрезано поле WorkTime для записи {dto.Code}");
                    }

                    var countryCode = dto.CountryCode ?? "RU";
                    if (countryCode.Length > 50)
                    {
                        countryCode = countryCode.Substring(0, 50);
                        _logger.LogDebug($"Обрезано поле CountryCode для записи {dto.Code}");
                    }

                    var office = new Office
                    {
                        Code = dto.Code,
                        CityCode = dto.CityCode,
                        Uuid = dto.Uuid,
                        Type = ParseOfficeType(dto.Type),
                        CountryCode = countryCode,
                        Coordinates = new Coordinates
                        {
                            Latitude = dto.Coordinates?.Latitude ?? 0,
                            Longitude = dto.Coordinates?.Longitude ?? 0
                        },
                        AddressRegion = dto.Address?.Region,
                        AddressCity = dto.Address?.City,
                        AddressStreet = dto.Address?.Street,
                        AddressHouseNumber = addressHouseNumber,
                        AddressApartment = dto.Address?.Apartment,
                        WorkTime = workTime
                    };

                    // Добавляем телефоны
                    if (dto.Phones != null)
                    {
                        foreach (var phoneDto in dto.Phones)
                        {
                            if (!string.IsNullOrEmpty(phoneDto.Number))
                            {
                                var phoneNumber = phoneDto.Number;
                                if (phoneNumber.Length > 50)
                                {
                                    phoneNumber = phoneNumber.Substring(0, 50);
                                    _logger.LogDebug($"Обрезано поле Phone.Number для записи {dto.Code}");
                                }

                                var phoneDescription = phoneDto.Description;
                                if (phoneDescription != null && phoneDescription.Length > 200)
                                {
                                    phoneDescription = phoneDescription.Substring(0, 200);
                                    _logger.LogDebug($"Обрезано поле Phone.Description для записи {dto.Code}");
                                }

                                office.Phones.Add(new Phone
                                {
                                    PhoneNumber = phoneNumber,
                                    Additional = phoneDescription
                                });
                            }
                        }
                    }

                    offices.Add(office);
                    successCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Ошибка при обработке записи с Code={dto.Code}. Запись пропущена.");
                    errorCount++;
                }
            }

            if (offices.Count > 0)
            {
                try
                {
                    // Используем транзакцию для обеспечения целостности данных
                    using var transaction = await dbContext.Database.BeginTransactionAsync();

                    try
                    {
                        await dbContext.Offices.AddRangeAsync(offices);
                        await dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        _logger.LogInformation($"Успешно сохранено {successCount} записей. Пропущено {errorCount} записей из-за ошибок.");
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Ошибка при сохранении данных в базу. Транзакция откачена.");
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Критическая ошибка при сохранении данных");
                    throw;
                }
            }
            else
            {
                _logger.LogWarning("Нет валидных записей для сохранения");
            }
        }

        private OfficeType ParseOfficeType(string? type)
        {
            if (string.IsNullOrEmpty(type))
                return OfficeType.PVZ;

            return type.ToLower() switch
            {
                "terminal" or "postamat" => OfficeType.POSTAMAT,
                "office" or "pvz" => OfficeType.PVZ,
                "warehouse" => OfficeType.WAREHOUSE,
                _ => OfficeType.PVZ
            };
        }
    }
}