using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CategoryName { get; set; }

        public string? UserId { get; set; }  // Made nullable with ?

        public bool IsDefault { get; set; } = false;
    }
}