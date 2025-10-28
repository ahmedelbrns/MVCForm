using Demo.DAL.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewModels
{
    public class EmployeeDeleteViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        //[RegularExpression("^[0-9]{1,3}-[a-Az-Z]{5,10}-[a-Az-Z]{4,10}-[a-Az-Z]{5,10}$",
        //                  ErrorMessage = "Address must like  123-street-city-country")]
        public string Address { get; set; }

        public decimal Salary { get; set; }
        public string? ImageName { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime CreationDate { get; set; } //= DateTime.Now;

        public int? DepartmentId { get; set; }
        ////optional? => ondelete restrict, nullable
        ////required => ondelete cascade

        //// Navigation Property
        [InverseProperty("Employees")]
        public Department Department { get; set; }
    }
}
