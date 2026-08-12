
using System.Text.Json.Serialization;

namespace VendorInvoiceApi.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        public string VendorName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [JsonIgnore]
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}