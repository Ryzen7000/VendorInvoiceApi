namespace VendorInvoiceApi.DTOs
{
    public class VendorResponseDto
    {
        public int Id { get; set; }

        public string VendorName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}