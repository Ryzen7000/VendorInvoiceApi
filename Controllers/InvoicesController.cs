using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorInvoiceApi.Data;
using VendorInvoiceApi.DTOs;
using VendorInvoiceApi.Models;

namespace VendorInvoiceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoicesController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/invoices
        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check vendor exists
            var vendor = await _context.Vendors.FindAsync(dto.VendorId);

            if (vendor == null)
            {
                return NotFound(new
                {
                    message = "Vendor not found."
                });
            }

            //// Check vendor is active
            //if (!vendor.IsActive)
            //{
            //    return BadRequest(new
            //    {
            //        message = "Invoice cannot be created for an inactive vendor."
            //    });
            //}

            // OLD: Manual invoice number validation
            //if (string.IsNullOrWhiteSpace(dto.InvoiceNumber))
            //{
            //    return BadRequest(new
            //    {
            //        message = "Invoice number is required."
            //    });
            //}

            // OLD: Duplicate invoice number check
            //var invoiceExists = await _context.Invoices
            //    .AnyAsync(x => x.InvoiceNumber == dto.InvoiceNumber);

            //if (invoiceExists)
            //{
            //    return Conflict(new
            //    {
            //        message = "Invoice number already exists."
            //    });
            //}

            // NEW: Auto-generate Invoice Number
            var existingInvoiceNumbers = await _context.Invoices
                .Where(x => x.InvoiceNumber.StartsWith("INV-"))
                .Select(x => x.InvoiceNumber)
                .ToListAsync();

            int nextInvoiceNumber = 1001;

            foreach (var invoiceNumber in existingInvoiceNumbers)
            {
                if (int.TryParse(
                    invoiceNumber.Replace("INV-", ""),
                    out int number))
                {
                    if (number >= nextInvoiceNumber)
                    {
                        nextInvoiceNumber = number + 1;
                    }
                }
            }

            string generatedInvoiceNumber = $"INV-{nextInvoiceNumber}";

            // Check amount
            if (dto.Amount <= 0)
            {
                return BadRequest(new
                {
                    message = "Amount must be greater than zero."
                });
            }

            var invoice = new Invoice
            {
                VendorId = dto.VendorId,

                // NEW: Auto-generated Invoice Number
                InvoiceNumber = generatedInvoiceNumber,

                // Convert InvoiceDate to UTC for PostgreSQL
                InvoiceDate = DateTime.SpecifyKind(
                    dto.InvoiceDate,
                    DateTimeKind.Utc
                ),

                Amount = dto.Amount,
                Status = "Unpaid",
                CreatedDate = DateTime.UtcNow,
                PaidDate = null
            };

            _context.Invoices.Add(invoice);

            await _context.SaveChangesAsync();

            // Create response DTO
            var response = new InvoiceResponseDto
            {
                Id = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                Amount = invoice.Amount,
                Status = invoice.Status,
                CreatedDate = invoice.CreatedDate,
                PaidDate = invoice.PaidDate
            };

            return CreatedAtAction(
                nameof(GetInvoice),
                new { id = invoice.Id },
                response
            );
        }

        // GET: api/invoices/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound(new
                {
                    message = "Invoice not found."
                });
            }

            // Create response DTO
            var response = new InvoiceResponseDto
            {
                Id = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                Amount = invoice.Amount,
                Status = invoice.Status,
                CreatedDate = invoice.CreatedDate,
                PaidDate = invoice.PaidDate
            };

            return Ok(response);
        }

        // PUT: api/invoices/{invoiceId}/pay
        [HttpPut("{invoiceId}/pay")]
        public async Task<IActionResult> MarkInvoiceAsPaid(int invoiceId)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == invoiceId);

            if (invoice == null)
            {
                return NotFound(new
                {
                    message = "Invoice not found."
                });
            }

            // Already paid
            if (invoice.Status == "Paid")
            {
                return BadRequest(new
                {
                    message = "Invoice is already paid."
                });
            }

            invoice.Status = "Paid";
            invoice.PaidDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Create response DTO
            var response = new InvoiceResponseDto
            {
                Id = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                Amount = invoice.Amount,
                Status = invoice.Status,
                CreatedDate = invoice.CreatedDate,
                PaidDate = invoice.PaidDate
            };

            return Ok(new
            {
                message = "Invoice marked as paid successfully.",
                invoice = response
            });
        }
    }
}