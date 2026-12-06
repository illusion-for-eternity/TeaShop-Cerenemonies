using AutoMapper;
using DataModel.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Enums;
using ServiceContracts.DTO.Tea;
//додати обробку помилок в контрелахх (вімдповіді+модел валідейшон)
namespace TeaShop.Controllers
{
    [Route("[controller]")]
    public class TeaController : Controller
    {
        private readonly ITeaService _teaService;

        private readonly IBrandService _brandService;

        public TeaController(ITeaService teaService, IBrandService brandService)
        {
            _teaService = teaService;
            _brandService = brandService;
        }

        [Route("/")]
        [Route("GetAll")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<TeaResponse> teaResponses = await _teaService.GetAllTeas();
            return View("Index", teaResponses);
        }

        [HttpGet("[action]/{guid:guid}")]
        public async Task<IActionResult> GetById(Guid guid)
        {
            TeaResponse? teaResponse = await _teaService.GetTeaByIdAsync(guid);
            if (teaResponse == null)
            {
                return NotFound();
            }

            return View("Details", teaResponse);
        }

        [HttpPost("[action]")]
        [Authorize(Roles = nameof(UserTypeOptions.Admin))]
        public async Task<IActionResult> Add(TeaRequest teaRequest)
        {
            await _teaService.AddTea(teaRequest);
            return RedirectToAction("GetAll", "Tea");
        }

        [HttpGet("[action]")]
        [Authorize(Roles = nameof(UserTypeOptions.Admin))]
        public async Task<IActionResult> Add()
        {
            List<BrandResponse> brands = await _brandService.GetAllBrands();
            ViewData["brandsList"] = brands;
            return View();
        }

        [HttpGet("[action]/{guid:guid}")]
        [Authorize(Roles = nameof(UserTypeOptions.Admin))]
        public async Task<IActionResult> Update(Guid guid)
        {
            TeaResponse? teaResponse = await _teaService.GetTeaByIdAsync(guid);
            if (teaResponse == null)
            {
                return NotFound("vycfvguhb");
            }
            List<BrandResponse> brands = await _brandService.GetAllBrands();
            ViewData["brandsList"] = brands;
            ViewData["TeaId"] = guid;
            TeaRequest teaRequest = teaResponse.ToTeaRequest();
            return View(teaRequest);
        }

        [HttpPost("[action]/{guid:guid}")]
        [Authorize(Roles = nameof(UserTypeOptions.Admin))]
        public async Task<IActionResult> Update(Guid guid, TeaRequest teaRequest)
        {
            await _teaService.UpdateTeaAsync(guid, teaRequest);
            return RedirectToAction("GetAll", "Tea");
        }

        [HttpPost("[action]/{guid:guid}")]
        [Authorize(Roles = nameof(UserTypeOptions.Admin))]
        public async Task<IActionResult> Delete(Guid guid)
        {
            bool result = await _teaService.DeleteTea(guid);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(GetAll));
        }
    }
}