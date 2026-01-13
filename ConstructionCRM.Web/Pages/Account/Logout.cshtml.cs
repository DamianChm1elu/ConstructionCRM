using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ConstructionCRM.Web.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToPage("/Account/Login");
        }
        
        public async Task<IActionResult> OnPostAsync()
        {
             await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToPage("/Account/Login");
        }
    }
}
