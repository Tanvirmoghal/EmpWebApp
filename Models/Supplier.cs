using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }
        [Required]
        [DisplayName("Supplier Code")]
        [Column(TypeName  = "nvarchar(20)")]
        public string SupplierCode { get; set; }
        [DisplayName("Supplier Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string SupplierName { get; set; }
        [DisplayName("Address")]
        [Column(TypeName = "nvarchar(300)")]
        public string Address { get; set; }
        [DisplayName("Contact Person")]
        [Column(TypeName = "nvarchar(100)")]
        public string  ContactPerson { get; set; }
        [DisplayName("Contact No")]
        [Column(TypeName = "nvarchar(50)")]
        public string ContactNo { get; set; }
        [DisplayName("Supplier Type")]
        [Column(TypeName = "nvarchar(20)")]
        public string SupplierType { get; set; }


    }
}
