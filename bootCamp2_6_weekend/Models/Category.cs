using System.ComponentModel.DataAnnotations;

namespace bootCamp2_6_weekend.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }
        
    }
}
