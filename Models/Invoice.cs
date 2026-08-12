using System.Text.Json.Serialization;

namespace VendorInvoiceApi.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public int VendorId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; } = "Unpaid";

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? PaidDate { get; set; }

        [JsonIgnore]
        public Vendor? Vendor { get; set; }
    }
}