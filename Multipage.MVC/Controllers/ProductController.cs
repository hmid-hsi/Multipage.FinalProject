using Microsoft.AspNetCore.Mvc;
using Multipage.MVC.ApplicationServices.Dtos;
using Multipage.MVC.ApplicationServices.Services.Contracts;

namespace Multipage.MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductApplicationService _productApplicationService;

        #region [ - Ctor - ]
        public ProductController(IProductApplicationService productAppService)
        {
            _productApplicationService = productAppService;
        }
        #endregion

        #region [ - Index - ]
        public async Task<IActionResult> Index()
        {
            var response = await _productApplicationService.GetAll();

            if (!response.IsSuccessful)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return View(new GetAllProductDto());
            }

            return View(response.Result ?? new GetAllProductDto());
        }
        #endregion

        #region [ - Details - ]
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _productApplicationService.GetById(id.Value);

            if (!response.IsSuccessful)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return NotFound();
            }

            if (response.Result == null)
            {
                return NotFound();
            }

            return View(response.Result);
        }
        #endregion

        #region [ - Create - ]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                var response = await _productApplicationService.Post(productDto);

                if (!response.IsSuccessful)
                {
                    TempData["ErrorMessage"] = response.ErrorMessage;
                    return View(productDto);
                }

                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(productDto);
        }
        #endregion

        #region [ - Edit - ]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _productApplicationService.GetById(id.Value);

            if (!response.IsSuccessful)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return NotFound();
            }

            if (response.Result == null)
            {
                return NotFound();
            }

            var editDto = new PutProductDto
            {
                Id = response.Result.Id,
                Title = response.Result.Title,
                Quantity = response.Result.Quantity,
                UnitPrice = response.Result.UnitPrice
            };

            return View(editDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PutProductDto productDto)
        {
            if (id != productDto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var response = await _productApplicationService.Put(productDto);

                if (!response.IsSuccessful)
                {
                    TempData["ErrorMessage"] = response.ErrorMessage;
                    return View(productDto);
                }

                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction(nameof(Index));
            }
            return View(productDto);
        }
        #endregion

        #region [ - Delete - ]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _productApplicationService.GetById(id.Value);

            if (!response.IsSuccessful)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return NotFound();
            }

            if (response.Result == null)
            {
                return NotFound();
            }

            return View(response.Result);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var response = await _productApplicationService.Delete(new DeleteProductDto { Id = id });

            if (!response.IsSuccessful)
            {
                TempData["ErrorMessage"] = response.ErrorMessage;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = response.Message;
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
