namespace VendorInvoiceApi.DTOs
{
    public class InvoiceResponseDto
    {
        public int  Id { get; set; }

        public int VendorId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}