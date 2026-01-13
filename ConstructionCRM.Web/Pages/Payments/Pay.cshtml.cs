using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConstructionCRM.Web.Pages.Payments
{
    public class PayModel : PageModel
    {
        private readonly ConstructionContext _context;

        public PayModel(ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int OrderId { get; set; }

        public Order? Order { get; set; }
        public bool IsProcessing { get; set; }

        [BindProperty, Required]
        public string CardHolder { get; set; } = string.Empty;

        [BindProperty, Required]
        public string CardNumber { get; set; } = string.Empty;

        [BindProperty, Required]
        public string ExpiryDate { get; set; } = string.Empty;

        [BindProperty, Required]
        public string Cvv { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            Order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == OrderId);

            if (Order == null)
            {
                return NotFound();
            }

            // Optional: Check if logged in user owns this order (Security)
            // For now, assuming demo or simple check if needed

            if (Order.IsPaid)
            {
                return RedirectToPage("./Success");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
             Order = await _context.Orders.FindAsync(OrderId);
             if (Order == null) return NotFound();

             if (!ModelState.IsValid)
             {
                 return Page();
             }

             // Simulate Payment Gateway Delay
             IsProcessing = true;
             await Task.Delay(2000); 

             // Mark as Paid
             Order.IsPaid = true;
             // Order.Status = OrderStatus.ProductionPending; // Maybe update status too?
             
             await _context.SaveChangesAsync();
             
             return RedirectToPage("./Success");
        }
    }
}
