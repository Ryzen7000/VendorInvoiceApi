using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorInvoiceApi.Data;
using VendorInvoiceApi.DTOs;
using VendorInvoiceApi.Models;

namespace VendorInvoiceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendorsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/vendors
        [HttpPost]
        public async Task<IActionResult> CreateVendor(CreateVendorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var vendor = new Vendor
            {
                VendorName = dto.VendorName,
                Email = dto.Email,
                IsActive = dto.IsActive
            };

            _context.Vendors.Add(vendor);

            await _context.SaveChangesAsync();

            var response = new VendorResponseDto
            {
                Id = vendor.Id,
                VendorName = vendor.VendorName,
                Email = vendor.Email,
                IsActive = vendor.IsActive
            };

            return CreatedAtAction(
                nameof(GetVendor),
                new { id = vendor.Id },
                response
            );
        }

        // GET: api/vendors/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetVendor(int id)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == id);

            if (vendor == null)
            {
                return NotFound(new
                {
                    message = "Vendor not found."
                });
            }

            var response = new VendorResponseDto
            {
                Id = vendor.Id,
                VendorName = vendor.VendorName,
                Email = vendor.Email,
                IsActive = vendor.IsActive
            };

            return Ok(response);
        }

        // GET: api/vendors/{vendorId}/invoices
        [HttpGet("{vendorId}/invoices")]
        public async Task<IActionResult> GetInvoicesByVendor(int vendorId)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == vendorId);

            if (vendor == null)
            {
                return NotFound(new
                {
                    message = "Vendor not found."
                });
            }

            var invoices = await _context.Invoices
                .Where(x => x.VendorId == vendorId)
                .OrderByDescending(x => x.InvoiceDate)
                .Select(x => new InvoiceResponseDto
                {
                    Id = x.Id,
                    VendorId = x.VendorId,
                    InvoiceNumber = x.InvoiceNumber,
                    InvoiceDate = x.InvoiceDate,
                    Amount = x.Amount,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    PaidDate = x.PaidDate
                })
                .ToListAsync();

            return Ok(invoices);
        }
    }
}