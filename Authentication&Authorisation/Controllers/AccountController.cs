using Authentication_Authorisation.Models;
using Authentication_Authorisation.ViewModels; 
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Authentication_Authorisation.Controllers
{

    public class AccountController : Controller
    {

        private readonly  UserManager<IdentityUser> _userManager;  
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(
                 UserManager<IdentityUser> userManager,
                SignInManager<IdentityUser> signInManager
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        //Registration Page
        [HttpGet]

        public IActionResult Register() 
        {
            return View();
        }

        //Registration Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName=model.Email,
                Email=model.Email
            };

            var result= await _userManager.CreateAsync(user,model.Password);
            if (result.Succeeded) 
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Admin"); 
            }

            foreach(var error in result.Errors) 
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        //Login Page
        [HttpGet]
       // [ValidateAntiForgeryToken]
        public IActionResult Login() 
        {
            return View();
        }

        //Login Submit
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model) 
        {
            if (!ModelState.IsValid) 
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure:true
                );

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null && await _userManager.IsInRoleAsync(user,"Admin")) 
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Student");
            }

            ModelState.AddModelError("", "Invalid login attempt");
            return View(model);
        }

        //Logout
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout() 
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }




        public IActionResult Index()
        {
            return View();
        }
    }
}
