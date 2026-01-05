using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        public string? UserId { get; set; }  // Made nullable

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }  // Made nullable

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime ExpenseDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}