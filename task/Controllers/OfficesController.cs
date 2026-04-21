using Microsoft.AspNetCore.Mvc;
using Task.Application.DTO.Api;
using Task.Application.Interfaces;

namespace Task.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfficesController : ControllerBase
    {
        private readonly IOfficeService _officeService;

        public OfficesController(IOfficeService officeService)
        {
            _officeService = officeService;
        }

        /// <summary>
        /// Поиск офисов по городу
        /// </summary>
        [HttpGet("search/city/{city}")]
        public async Task<ActionResult<IEnumerable<OfficeResponse>>> SearchByCity(string city)
        {
            var offices = await _officeService.SearchByCityAsync(city);
            return Ok(offices);
        }

        /// <summary>
        /// Поиск офисов по идентификатору города
        /// </summary>
        [HttpGet("search/citycode/{cityId}")]
        public async Task<ActionResult<IEnumerable<OfficeResponse>>> SearchByCityId(int cityId)
        {
            var offices = await _officeService.SearchByCityIdAsync(cityId);
            return Ok(offices);
        }

    }
}
