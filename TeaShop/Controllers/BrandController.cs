using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Enums;

namespace TeaShop.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = nameof(UserTypeOptions.Admin))]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;
        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [Route("GetAll")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            List<BrandResponse> brandResponses = await _brandService.GetAllBrands();

            return View("Index", brandResponses);
        }

        [HttpGet("[action]/{guid:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid guid)
        {
            BrandResponse? brandResponse =
                await _brandService.GetBrandByIdAsync(guid);

            if (brandResponse == null)
            {
                return NotFound();
            }

            ViewBag.Teas = await _brandService.GetBrandTeas(guid);

            return View("Details", brandResponse);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Add(BrandRequest brandRequest)
        {
            await _brandService.AddBrand(brandRequest);

            return RedirectToAction("GetAll", "Brand");
        }

        [HttpGet("[action]")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpGet("[action]/{guid:guid}")]
        public async Task<IActionResult> Update(Guid guid)
        {
            BrandResponse? brandResponse =
                await _brandService.GetBrandByIdAsync(guid);

            if (brandResponse == null)
            {
                return NotFound();
            }

            return View(brandResponse);
        }

        [HttpPost("[action]/{guid:guid}")]
        public async Task<IActionResult> Update(
            Guid guid, BrandRequest brandRequest)
        {
            await _brandService.UpdateBrandAsync(guid, brandRequest);

            return RedirectToAction("GetAll", "Brand");
        }

        [HttpPost("[action]/{guid:guid}")]
        public async Task<IActionResult> Delete(Guid guid)
        {
            bool result = await _brandService.DeleteBrand(guid);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("GetAll", "Brand");
        }
    }
}