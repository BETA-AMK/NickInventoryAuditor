using Microsoft.AspNetCore.Mvc;
using NickInventoryAuditor.DataAccess.Repositories;

namespace NickInventoryAuditor.Controllers
{
    public class AllocateController : Controller
    {
        private IProductRepository _productRepository;

        public AllocateController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }


        [HttpGet]
        public IActionResult Index(string location)
        {
            return View(model: location);
        }

        public JsonResult AllocateProduct(long barcode, string location)
        {
            try
            {
                string type = _productRepository.IdentifyCodeType(barcode);
                bool isSuccess = false;
                switch (type)
                {
                    case "barcode":
                        isSuccess = _productRepository.UpdateProductLocationByBarcode(barcode, location);
                        break;
                    case "pcode":
                        isSuccess = _productRepository.UpdateProductLocationById(barcode, location);
                        break;
                    case "nvalid":
                        isSuccess = false;
                        break;
                    default:
                        break;
                }

                string message = string.Empty;

                if (isSuccess)
                {
                    message = $"محصول {barcode} به قسمت {location} اضافه شد.";
                }
                else
                {
                    message = $"خطا در اضافه کردن محصول {barcode} به {location} !!!";
                }

                return Json(new { success = isSuccess, message });
            }
            catch
            {
                return Json(new { success = false, message = "خطای سروری !" });
            }
        }

        [Route("/PreAllocate")]
        public IActionResult PreAllocate()
        {
            return View();
        }
    }
}
