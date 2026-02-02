namespace AdminPanel.Areas.Identity.Pages.Account;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {

        if (!ModelState.IsValid)
            return Page();
        
        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }

       // var roles = await _userManager.GetRolesAsync(user);
        //Console.WriteLine($"User roles: {string.Join(",", roles)}");


        var result = await _signInManager.PasswordSignInAsync(
        user.UserName!,   // ✅ IMPORTANT CHANGE
        Input.Password,
        isPersistent: false,
        lockoutOnFailure: false);

    if (result.Succeeded)
        {
            // 🔐 ROLE-BASED REDIRECT
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                // ✅ MVC controller redirect (NOT Razor Pages)
                return RedirectToAction(
                    actionName: "Dashboard",
                    controllerName: "Admin",
                    routeValues: new { area = "Admin" }
                );
            }
            // Normal users
            return LocalRedirect(returnUrl ?? "/");
        }

    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
    return Page();
    }
}