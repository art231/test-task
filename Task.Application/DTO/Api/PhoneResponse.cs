namespace Task.Application.DTO.Api
{
    public class PhoneResponse
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}