using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Models
{
    public class Purchase
    {
        [Key]
        public int PurchaseId { get; set; }
        [DisplayName("Supplier")]
        public int SupplierId { get; set; }
        [Column(TypeName ="nvarchar(50)")]
        [DisplayName("Challan No")]
        public string ChallanNo { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}")]
        [DisplayName("Challan Date")]
        public DateTime? ChallanDate { get; set; }
        [DisplayName("Product")]
        public int ProductId { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        [DisplayName("Purchase Qty")]
        public decimal PurchaseQty { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        [DisplayName("Unit Price")]
        public decimal UnitPrice { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal VAT { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        [DisplayName("Total Price")]
        public decimal TotalPrice { get; set; }
        [Column(TypeName = "nvarchar(200)")]
        public string Remarks { get; set; }



        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }


        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

    }
}
