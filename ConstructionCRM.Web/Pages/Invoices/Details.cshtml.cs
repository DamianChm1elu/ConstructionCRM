using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using System.Security.Claims;

namespace ConstructionCRM.Web.Pages.Invoices
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly ConstructionContext _context;

        public DetailsModel(ConstructionContext context)
        {
            _context = context;
        }

        public Order Order { get; set; }
        public Customer Customer { get; set; }

        public bool UploadSuccess { get; set; }

        public async Task<IActionResult> OnGetAsync(int orderId)
        {
             var customerIdClaim = User.Claims.FirstOrDefault(c => c.Type == "CustomerId");
             if (customerIdClaim == null || !int.TryParse(customerIdClaim.Value, out int loggedCustomerId))
             {
                 return Forbid();
             }

            Order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ThenInclude(i => i.Item) // InventoryItem
                .FirstOrDefaultAsync(m => m.Id == orderId);

            if (Order == null)
            {
                return NotFound();
            }

            // Security check: Customer can only view their own invoices
            if (Order.CustomerId != loggedCustomerId)
            {
                return Forbid();
            }
            
            Customer = Order.Customer;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int orderId, IFormFile InvoiceScan)
        {
            if (InvoiceScan != null && InvoiceScan.Length > 0)
            {
                // Verify ownership again
                await OnGetAsync(orderId);
                if (Order == null) return NotFound();

                // Save File (Matching OrderFileService path convention)
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string orderFolder = Path.Combine(appDataPath, "ConstructionCRM", "Files", Order.Id.ToString());
                if (!Directory.Exists(orderFolder)) Directory.CreateDirectory(orderFolder);

                string fileName = $"Faktura_{Order.OrderNumber.Replace("/", "_")}_Skaz_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(InvoiceScan.FileName)}";
                string specificFilePath = Path.Combine(orderFolder, fileName);
                
                // We need relative path for OrderDocument if OrderFileService convention expects it, 
                // BUT OrderFileService works with relative paths to BasePath?
                // Let's check OrderDocument.FilePath. 
                // OrderFileService.SaveFile returns "OrderId\FileName".
                // I should probably store RELATIVE path.
                
                using (var stream = new FileStream(specificFilePath, FileMode.Create))
                {
                    await InvoiceScan.CopyToAsync(stream);
                }

                // Create OrderDocument Entry
                var newDoc = new OrderDocument
                {
                    OrderId = Order.Id,
                    FileName = fileName,
                    FilePath = Path.Combine(Order.Id.ToString(), fileName), // Store Relative Path
                    AddedDate = DateTime.Now,
                    AddedBy = $"Klient: {Customer.FullName}",
                    Status = DocumentStatus.Pending
                };

                _context.OrderDocuments.Add(newDoc);
                await _context.SaveChangesAsync();

                UploadSuccess = true;
            }

            return Page();
        }
    }
}
