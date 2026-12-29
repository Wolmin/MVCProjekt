using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Rezerwacje.Data;
using Rezerwacje.Models;

namespace Rezerwacje.Areas.Identity.Pages.Account;

public class RegisterModel(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Podaj e-mail"), EmailAddress(ErrorMessage = "Niepoprawny e-mail")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Podaj hasło"), StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć {2}–{1} znaków")]
        [DataType(DataType.Password), Display(Name = "Hasło")]
        public string Password { get; set; } = "";

        [DataType(DataType.Password), Display(Name = "Powtórz hasło")]
        [Compare(nameof(Password), ErrorMessage = "Hasła nie są zgodne")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return Page();

        var user = new AppUser { UserName = Input.Email, Email = Input.Email };
        var result = await userManager.CreateAsync(user, Input.Password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, SeedData.UserRole);
            await signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
        return Page();
    }
}
