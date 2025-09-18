using System.ComponentModel.DataAnnotations;

namespace UserRegistration.Models
{
    public class User_Registration_Model
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public int RollId { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string UserEmail { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string TokanKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int createdBy { get; set; }
        public int updatedBy { get; set; }
        public int AcFlag { get; set; }

    }
}
