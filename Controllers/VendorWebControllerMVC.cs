using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorInvoiceApi.Data;
using VendorInvoiceApi.Models;

namespace VendorInvoiceApi.Controllers
{
    public class VendorWebControllerMVC : Controller
    {
        private readonly AppDbContext _context;

        public VendorWebControllerMVC(AppDbContext context)
        {
            _context = context;
        }

        // Vendor List Page
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vendors = await _context.Vendors
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View("VendorList", vendors);
        }

        // Create Vendor Page
        [HttpGet]
        public IActionResult Create()
        {
            return View("VendorCreate");
        }

        // Create Vendor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string VendorName,
            string Email,
            bool IsActive)
        {
            if (string.IsNullOrWhiteSpace(VendorName))
            {
                ModelState.AddModelError(
                    "VendorName",
                    "Vendor name is required.");
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Email is required.");
            }
            else if (!new System.ComponentModel.DataAnnotations
                .EmailAddressAttribute()
                .IsValid(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Please enter a valid email address.");
            }

            // Check duplicate email
            var emailExists = await _context.Vendors
                .AnyAsync(x => x.Email == Email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "Vendor with this email already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View("VendorCreate");
            }

            var vendor = new Vendor
            {
                VendorName = VendorName.Trim(),
                Email = Email.Trim(),
                IsActive = IsActive
            };

            _context.Vendors.Add(vendor);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Vendor created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Edit Vendor Page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == id);

            if (vendor == null)
            {
                return NotFound();
            }

            return View("VendorEdit", vendor);
        }

        // Update Vendor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string VendorName,
            string Email,
            bool IsActive)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == id);

            if (vendor == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(VendorName))
            {
                ModelState.AddModelError(
                    "VendorName",
                    "Vendor name is required.");
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Email is required.");
            }
            else if (!new System.ComponentModel.DataAnnotations
                .EmailAddressAttribute()
                .IsValid(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Please enter a valid email address.");
            }

            // Check duplicate email excluding current vendor
            var emailExists = await _context.Vendors
                .AnyAsync(x =>
                    x.Email == Email &&
                    x.Id != id);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "Another vendor with this email already exists.");
            }

            if (!ModelState.IsValid)
            {
                vendor.VendorName = VendorName;
                vendor.Email = Email;
                vendor.IsActive = IsActive;

                return View("VendorEdit", vendor);
            }

            vendor.VendorName = VendorName.Trim();
            vendor.Email = Email.Trim();
            vendor.IsActive = IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Vendor updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Delete Vendor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(x => x.Id == id);

            if (vendor == null)
            {
                return NotFound();
            }

            // Check whether vendor has invoices
            var hasInvoices = await _context.Invoices
                .AnyAsync(x => x.VendorId == id);

            if (hasInvoices)
            {
                TempData["ErrorMessage"] =
                    "This vendor cannot be deleted because invoices are associated with it.";

                return RedirectToAction(nameof(Index));
            }

            _context.Vendors.Remove(vendor);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Vendor deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}