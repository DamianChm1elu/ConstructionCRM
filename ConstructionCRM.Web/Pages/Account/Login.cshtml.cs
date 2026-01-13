using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using ConstructionCRM.Data;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly ConstructionContext _context;

        public LoginModel(ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Proszę podać email i hasło.";
                return Page();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email.ToLower() == Email.ToLower());

            if (customer == null || string.IsNullOrEmpty(customer.PasswordHash))
            {
                ErrorMessage = "Nieprawidłowe dane logowania.";
                return Page();
            }

            // Sprawdź flagę dostępu (jeśli istnieje)
            // Zakładamy, że pole PortalAccessEnabled istnieje w modelu
             if (!customer.PortalAccessEnabled)
            {
                ErrorMessage = "Brak dostępu do portalu. Skontaktuj się z biurem.";
                return Page();
            }

            // Weryfikacja hasła BCrypt
            bool isPasswordValid = false;
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(Password, customer.PasswordHash);
            }
            catch
            {
                // Fallback dla starych haseł (jeśli jakieś są, ale dla klientów to nowa funkcja więc raczej nie)
                isPasswordValid = false;
            }
            
            if (!isPasswordValid)
            {
                ErrorMessage = "Nieprawidłowe dane logowania.";
                return Page();
            }

            // Logowanie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, customer.FullName),
                new Claim(ClaimTypes.Email, customer.Email),
                new Claim("CustomerId", customer.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
            };

            await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);

            customer.LastPortalLogin = DateTime.Now;
            // await _context.SaveChangesAsync(); // Opcjonalne: zapis daty logowania (może rzucać błędy concurrency jeśli app desktopowa też pisze)
            // Na razie pominiemy zapis aby uniknąć blokady bazy (SQLite locked), chociaż w EF Core w trybie WAL powinno działać. 
            // Spróbujemy zapisać.
            try { 
                await _context.SaveChangesAsync();
            } catch { /* ignore lock */ }

            return RedirectToPage("/Dashboard/Index");
        }
    }
}
