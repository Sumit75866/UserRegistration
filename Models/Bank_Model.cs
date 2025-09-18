
using System.ComponentModel.DataAnnotations;

namespace UserRegistration.Models
{
    public class Bank_Model
    {
        [Key]
        public int BankId { get; set; }
        [Required]
        public string BankName { get; set; }
        [Required]
        public string Remark { get; set; }
        
        public int createdBy { get; set; }
        public int updatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
