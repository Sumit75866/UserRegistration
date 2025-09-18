using System.ComponentModel.DataAnnotations;

namespace UserRegistration.Models
{
    public class Roll_Model
    {
        [Key]
        public int RollId { get; set; }
        [Required]
        public string RollName { get; set; }
        [Required]
        public string RollMarak { get; set; }
        public int createdBy { get; set; }
        public int updatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
