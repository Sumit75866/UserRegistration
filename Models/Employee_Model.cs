using System.ComponentModel.DataAnnotations;

namespace UserRegistration.Models
{
    public class Employee_Model
    {
        [Key] 
        public int EmployeeId { get; set; }
        [Required]
        public string EmployeeCode { get; set; }
        [Required]
        public string EmployeeName { get; set; }
        [Required]
        public string EmployeeContact { get; set; }
        [Required]
        public  string EmployeePan { get; set; }
        [Required]
        public string  EmployeeEmail { get; set; } 
        [Required]
        public int  EmployeeBankId { get; set; }
        [Required]
        public string EmployeeBranch {  get; set; }
        [Required]
        public string EmployeeAccount { get; set; }
        [Required]
        public string EmployeeAddress { get; set; }
        public int createdBy { get; set; }
        public int updatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int AcFlag { get; set; }
    }
}
