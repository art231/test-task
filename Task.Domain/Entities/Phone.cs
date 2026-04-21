using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task.Domain.Entities
{
    public class Phone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Additional { get; set; }

        [ForeignKey("Office")]
        public int OfficeId { get; set; }

        public Office? Office { get; set; }

        public Phone() { }
    }
}