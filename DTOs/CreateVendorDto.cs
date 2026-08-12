using System.ComponentModel.DataAnnotations;

namespace VendorInvoiceApi.DTOs
{
    public class CreateVendorDto
    {
        [Required]
        public string VendorName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}