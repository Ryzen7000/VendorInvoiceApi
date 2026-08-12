using System.ComponentModel.DataAnnotations;

namespace VendorInvoiceApi.DTOs
{
    public class CreateInvoiceDto
    {
        [Required]
        public int VendorId { get; set; }

        //[Required]
        //public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public DateTime InvoiceDate { get; set; }

        [Required]
        public decimal Amount { get; set; }
    }
}