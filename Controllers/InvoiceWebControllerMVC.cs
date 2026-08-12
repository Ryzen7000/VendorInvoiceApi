using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorInvoiceApi.Data;
using VendorInvoiceApi.Models;

namespace VendorInvoiceApi.Controllers
{
    public class InvoiceWebControllerMVC : Controller
    {
        private readonly AppDbContext _context;

        public InvoiceWebControllerMVC(AppDbContext context)
        {
            _context = context;
        }

        // Invoice List Page
        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoices
                .Include(x => x.Vendor)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View("InvoiceList", invoices);
        }

        // Create Invoice Page
        [HttpGet]
        public async Task<IActionResult> Create(int? vendorId)
        {
            var vendors = await _context.Vendors
                .Where(x => x.IsActive)
                .OrderBy(x => x.VendorName)
                .ToListAsync();

            ViewBag.Vendors = vendors;
            ViewBag.SelectedVendorId = vendorId;

            // NEW: Generate Invoice Number for display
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

            string generatedInvoiceNumber =
                $"INV-{nextInvoiceNumber}";

            ViewBag.GeneratedInvoiceNumber =
                generatedInvoiceNumber;

            return View("InvoiceCreate");
        }

        // Create Invoice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int VendorId,
            string InvoiceNumber,
            DateTime InvoiceDate,
            decimal Amount)
        {
            // OLD: Manual Invoice Number validation
            //if (string.IsNullOrWhiteSpace(InvoiceNumber))
            //{
            //    ModelState.AddModelError(
            //        "InvoiceNumber",
            //        "Invoice number is required.");
            //}

            if (Amount <= 0)
            {
                ModelState.AddModelError(
                    "Amount",
                    "Amount must be greater than zero.");
            }

            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == VendorId);

            if (vendor == null)
            {
                ModelState.AddModelError(
                    "VendorId",
                    "Vendor not found.");
            }

            // OLD: Manual duplicate invoice number check
            //var invoiceExists = await _context.Invoices
            //    .AnyAsync(x => x.InvoiceNumber == InvoiceNumber);

            //if (invoiceExists)
            //{
            //    ModelState.AddModelError(
            //        "InvoiceNumber",
            //        "Invoice number already exists.");
            //}

            // NEW: Generate Invoice Number automatically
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

            string generatedInvoiceNumber =
                $"INV-{nextInvoiceNumber}";

            // If validation fails, reload vendors
            if (!ModelState.IsValid)
            {
                var vendors = await _context.Vendors
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.VendorName)
                    .ToListAsync();

                ViewBag.Vendors = vendors;
                ViewBag.SelectedVendorId = VendorId;

                // Show generated invoice number again
                ViewBag.GeneratedInvoiceNumber =
                    generatedInvoiceNumber;

                return View("InvoiceCreate");
            }

            var invoice = new Invoice
            {
                VendorId = VendorId,

                // NEW: Use automatically generated Invoice Number
                InvoiceNumber = generatedInvoiceNumber,

                InvoiceDate = DateTime.SpecifyKind(
                    InvoiceDate,
                    DateTimeKind.Utc),

                Amount = Amount,
                Status = "Unpaid",
                CreatedDate = DateTime.UtcNow,
                PaidDate = null
            };

            _context.Invoices.Add(invoice);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Invoice created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Edit Invoice Page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            return View("InvoiceEdit", invoice);
        }

        // Update Invoice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            int VendorId,
            string InvoiceNumber,
            DateTime InvoiceDate,
            decimal Amount)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(InvoiceNumber))
            {
                ModelState.AddModelError(
                    "InvoiceNumber",
                    "Invoice number is required.");
            }

            if (Amount <= 0)
            {
                ModelState.AddModelError(
                    "Amount",
                    "Amount must be greater than zero.");
            }

            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == VendorId);

            if (vendor == null)
            {
                ModelState.AddModelError(
                    "VendorId",
                    "Vendor not found.");
            }

            // Check duplicate invoice number,
            // excluding the current invoice
            var invoiceExists = await _context.Invoices
                .AnyAsync(x =>
                    x.InvoiceNumber == InvoiceNumber &&
                    x.Id != id);

            if (invoiceExists)
            {
                ModelState.AddModelError(
                    "InvoiceNumber",
                    "Invoice number already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View("InvoiceEdit", invoice);
            }

            invoice.VendorId = VendorId;
            invoice.InvoiceNumber = InvoiceNumber;

            invoice.InvoiceDate = DateTime.SpecifyKind(
                InvoiceDate,
                DateTimeKind.Utc);

            invoice.Amount = Amount;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Invoice updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Mark Invoice as Paid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            // Check if already paid
            if (invoice.Status == "Paid")
            {
                TempData["ErrorMessage"] =
                    "Invoice is already paid.";

                return RedirectToAction(nameof(Index));
            }

            // Update invoice status and paid date
            invoice.Status = "Paid";
            invoice.PaidDate = DateTime.UtcNow;

            // Explicitly mark entity as modified
            _context.Entry(invoice).State =
                EntityState.Modified;

            // Save changes to PostgreSQL
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Invoice marked as paid successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Delete Invoice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            _context.Invoices.Remove(invoice);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Invoice deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}