using DataModel.IdentityEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ServiceContracts.DTO;
using ServiceContracts.ServiceContracts;

namespace TeaShop.Controllers
{
    [Route("[controller]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly ICartService _cartService;

        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ICartService cartService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _cartService = cartService;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (ModelState.IsValid == false)//add in the View Later
            {
                ViewBag.Errors = ModelState.Values.SelectMany(prop => prop.Errors)
                //each property may have one or more errors
                .Select(temp => temp.ErrorMessage);
                return View(registerDTO);
            }

            ApplicationUser applicationUser = new ApplicationUser()
            {
                PersonName = registerDTO.PersonName,
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.Phone,
                UserName = registerDTO.Email
            };

            IdentityResult identityResult = await _userManager.CreateAsync(applicationUser, registerDTO.Password!);

            if (identityResult.Succeeded)
            {
                await _signInManager.SignInAsync(applicationUser, isPersistent: false);//later TRUE?
                await _cartService.CreateCart(applicationUser.Id);
                return RedirectToAction(nameof(TeaController.GetAll), "Tea");
            }
            else
            {
                foreach (var error in identityResult.Errors)
                {
                    if (error.Code.StartsWith(nameof(registerDTO.Password)))
                    {
                        ModelState.AddModelError(nameof(registerDTO.Password), error.Description);
                    }
                    else if (error.Code.StartsWith(nameof(registerDTO.Email)))
                    {
                        ModelState.AddModelError(nameof(registerDTO.Email), error.Description);
                    }
                    else if (error.Code.StartsWith(nameof(registerDTO.Phone)))
                    {
                        ModelState.AddModelError(nameof(registerDTO.Phone), error.Description);
                    }
                }
                return View(registerDTO);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var result = await _signInManager.PasswordSignInAsync(loginDTO.Email!, loginDTO.Password!, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(TeaController.GetAll), "Tea");
            }
            // ModelState.AddModelError("Login", "Invalid email or password");
            ViewData["Login"] = "Invalid email or password";

            return View(loginDTO);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(TeaController.GetAll), "Tea");
        }
    }
}