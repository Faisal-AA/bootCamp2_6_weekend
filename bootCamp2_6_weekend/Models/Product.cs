using System.ComponentModel.DataAnnotations;

namespace bootCamp2_6_weekend.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public double? Price { get; set; }
    }
}