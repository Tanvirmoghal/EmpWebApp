using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.DTO
{
    public class PurchaseDTO
    {
        
        public int? PurchaseId { get; set; }
        public int? SupplierId { get; set; }
        public string ChallanNo { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}")]
        public DateTime? ChallanDate { get; set; }
        public int? ProductId { get; set; }
        public decimal? PurchaseQty { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? VAT { get; set; }
        public decimal? TotalPrice { get; set; }
        public string Remarks { get; set; }

        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }

    }
}
