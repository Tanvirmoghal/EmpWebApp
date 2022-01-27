using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        [DisplayName("Product Code")]
        [Column(TypeName = "nvarchar(50)")]
        public string ProductCode { get; set; }
        [Required]
        [DisplayName("Product Name")]
        [Column(TypeName = "nvarchar(150)")]
        public string ProductName { get; set; }
        [DisplayName("Product Type")]
        [Column(TypeName = "nvarchar(20)")]
        public string ProductType { get; set; }
        [DisplayName("Unit Price")]
        [Column(TypeName = "decimal(18,4)")]
        public decimal UnitPrice { get; set; }
        [DisplayName("VAT Percent")]
        [Column(TypeName = "decimal(18,4)")]
        public double VATPer { get; set; }
        public int  Status { get; set; }
    }
}
