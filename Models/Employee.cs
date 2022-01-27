using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        [DisplayName("Employee Name")]
        [Column(TypeName ="nvarchar(150)")]
        public string EmployeeName { get; set; }
        [Column(TypeName = "nvarchar(20)")]
        [DisplayName("Emp. Code")]
        public string EmpCode { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string Designation { get; set; }
        [Column(TypeName = "nvarchar(250)")]
        [DisplayName("Emp. Location")]
        public string EmpLocation { get; set; }
    }
}
