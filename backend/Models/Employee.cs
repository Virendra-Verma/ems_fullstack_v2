using System;
using System.ComponentModel.DataAnnotations;

namespace Ems.Backend.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Department { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string Role { get; set; }
        public decimal? Salary { get; set; }
    }
}
