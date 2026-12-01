using System.Security.Claims;
using DataModel.IdentityEntities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Enums;
using ServiceContracts.ServiceContracts;

namespace TeaShop.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = nameof(UserTypeOptions.User))]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService, UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        [HttpPost]
        [Route("[action]/{teaId}")]
        public async Task<IActionResult> AddItemToCart(Guid teaId)
        {
            ApplicationUser? applicationUser = await _userManager.GetUserAsync(User);
            if (applicationUser == null)
            {
                return NotFound("User is not LogedIn");
            }
            await _cartService.AddItemToCart(applicationUser.Id, teaId);
            return RedirectToAction(nameof(TeaController.GetById), "Tea", new { guid = teaId });
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetCart()
        {
            ApplicationUser? applicationUser = await _userManager.GetUserAsync(User);
            if (applicationUser == null)
            {
                return NotFound("User is not LogedIn");
            }

            CartDTO cartDTO = await _cartService.GetCart(applicationUser.Id);
            return View(cartDTO);
        }

        [HttpPost]
        [Route("[action]/{teaId}")]
        public async Task<IActionResult> UpdateItemQuantity(Guid teaId, int quantity)
        {
            ApplicationUser? applicationUser = await _userManager.GetUserAsync(User);
            if (applicationUser == null)
            {
                return NotFound("User is not LogedIn");
            }
            await _cartService.UpdateItemQuantity(applicationUser.Id, teaId, quantity);
            return RedirectToAction(nameof(GetCart), "Cart");
        }

        [HttpPost]
        [Route("[action]/{teaId}")]
        public async Task<IActionResult> DeleteItemFromCart(Guid teaId)
        {
            ApplicationUser? applicationUser = await _userManager.GetUserAsync(User);
            if (applicationUser == null)
            {
                return NotFound("User is not LogedIn");
            }
            await _cartService.DeleteItemFromCart(applicationUser.Id, teaId);
            return RedirectToAction(nameof(GetCart), "Cart");
        }

        [HttpPost]
        [Route("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OrderConfirmation()
        {
            ApplicationUser? applicationUser =
                await _userManager.GetUserAsync(User);

            if (applicationUser == null)
            {
                return NotFound();
            }

            CartDTO cart = await _cartService.GetCart(applicationUser.Id);

            if (!cart.Items.Any())
            {
                return RedirectToAction(nameof(GetCart));
            }

            await _cartService.ClearCart(applicationUser.Id);

            ViewBag.Email = applicationUser.Email;

            return View();
        }
    }
}