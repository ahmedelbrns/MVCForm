using Demo.DAL.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Max Length is 50 chars")]
        [MinLength(5, ErrorMessage = "Min Length is 5 chars")]
        public string Name { get; set; }
        [Range(20, 50, ErrorMessage = "Age must be between 20 and 50")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Address is required")]
        //[RegularExpression("^[0-9]{1,3}-[a-Az-Z]{5,10}-[a-Az-Z]{4,10}-[a-Az-Z]{5,10}$",
        //                  ErrorMessage = "Address must like  123-street-city-country")]
        [RegularExpression(@"^\d+\s*-\s*\w+\s*-\s*\w+\s*-\s*\w+$", ErrorMessage = "Address must follow format: 123-street-city-country")]
        public string Address { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        //image
        public string? ImageName { get; set; }
        [Display(Name = "Employee Image")]
        public IFormFile? Image { get; set; }  // For file upload
        //image

        public bool IsActive { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        //public DateTime CreationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please select a department")]
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        ////optional? => ondelete restrict, nullable
        ////required => ondelete cascade

        //// Navigation Property
        [InverseProperty("Employees")]
        public Department Department { get; set; }
    }
}
