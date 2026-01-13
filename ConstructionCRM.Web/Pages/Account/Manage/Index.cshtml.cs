using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using Microsoft.AspNetCore.Authorization;

namespace ConstructionCRM.Web.Pages.Account.Manage
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ConstructionContext _context;

        public IndexModel(ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Display(Name = "Telefon")]
            public string Phone { get; set; }

            [Display(Name = "Adres")]
            public string Address { get; set; }

            [Display(Name = "Miasto")]
            public string City { get; set; }

            [Display(Name = "Kod pocztowy")]
            public string PostalCode { get; set; }

            [Display(Name = "Obecne hasło")]
            [DataType(DataType.Password)]
            public string CurrentPassword { get; set; }

            [Display(Name = "Nowe hasło")]
            [DataType(DataType.Password)]
            public string NewPassword { get; set; }

            [Display(Name = "Potwierdź nowe hasło")]
            [DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessage = "Hasła nie są identyczne.")]
            public string ConfirmPassword { get; set; }
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var customer = await GetCurrentUserAsync();
            if (customer == null) return NotFound();

            Input = new InputModel
            {
                Phone = customer.Phone,
                Address = customer.Address,
                City = customer.City,
                PostalCode = customer.PostalCode
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var customer = await GetCurrentUserAsync();
            if (customer == null) return NotFound();

            // Update Info
            customer.Phone = Input.Phone;
            customer.Address = Input.Address;
            customer.City = Input.City;
            customer.PostalCode = Input.PostalCode;

            // Change Password Logic (Optional)
            if (!string.IsNullOrEmpty(Input.NewPassword))
            {
                if (string.IsNullOrEmpty(Input.CurrentPassword))
                {
                    ModelState.AddModelError(string.Empty, "Podaj obecne hasło, aby ustawić nowe.");
                    return Page();
                }

                if (!BCrypt.Net.BCrypt.Verify(Input.CurrentPassword, customer.PasswordHash))
                {
                     ModelState.AddModelError(string.Empty, "Obecne hasło jest nieprawidłowe.");
                     return Page();
                }

                customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(Input.NewPassword);
            }

            await _context.SaveChangesAsync();
            StatusMessage = "Twój profil został zaktualizowany";
            return RedirectToPage();
        }

        private async Task<Customer> GetCurrentUserAsync()
        {
             var customerIdClaim = User.Claims.FirstOrDefault(c => c.Type == "CustomerId");
             if (customerIdClaim != null && int.TryParse(customerIdClaim.Value, out int customerId))
             {
                 return await _context.Customers.FindAsync(customerId);
             }
             return null;
        }
    }
}
