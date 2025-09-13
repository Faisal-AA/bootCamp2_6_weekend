using System.ComponentModel.DataAnnotations;

namespace bootCamp2_6_weekend.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string JobTitle { get; set; }

        public string? Email { get; set; }

    }
}
