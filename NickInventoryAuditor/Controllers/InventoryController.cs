using Microsoft.AspNetCore.Mvc;
using NickInventoryAuditor.DataAccess.Models;
using NickInventoryAuditor.DataAccess.Repositories;
using NickInventoryAuditor.Models;
using NuGet.Protocol;

namespace NickInventoryAuditor.Controllers
{
    public class InventoryController : Controller
    {

        private IProductRepository _productRepository;

        public InventoryController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public IActionResult Index(int storeId, int stageNumber)
        {
            return View(new InventoryViewModel { StageNumber = stageNumber, StoreId = storeId });
        }

        [Route("/PreInventory")]
        public IActionResult PreInventory()
        {
            return View();
        }

        //[Route("/GetProduct/{id}")]
        public JsonResult GetProduct(long code, int storeId = -1, int stageNumber = -1)
        {
            try
            {
                Product? product = null;
                string message = "";
                var type = _productRepository.IdentifyCodeType(code);

                switch(type)
                {
                    case "barcode":
                        product = _productRepository.GetProductByBarcode(code, storeId);
                        break;
                    case "pcode":
                        product = _productRepository.GetProductById(code, storeId);
                        break;
                    case "nvalid":
                        message = "inputed value is not a vaild code !";
                        return Json(new { success = false, message });
                    default: break;
                }
                

                if (product != null) return Json(new { success = true, content = product });
                else return Json(new { success = false, message = "Product not found!" });
            }
            catch
            {
                return Json(new { success = false, message = "Error occured while processing request!" });
            }
        }

        public JsonResult EnterProduct(long code, int count, int storeId, int stageNum)
        {
            try
            {
                string message = string.Empty;
                Product? product = null;
                var codeType = _productRepository.IdentifyCodeType(code);
                switch (codeType)
                {
                    case "barcode":
                        product = _productRepository.GetProductByBarcode(code, storeId);
                        break;
                    case "pcode":
                        product = _productRepository.GetProductById(code, storeId);
                        break;
                    case "nvalid":
                        message = "code is not vaild for insert operation !";
                        break;
                    default:
                        break;
                }
                
                if (product == null) return Json(new { success = false , message});

                _productRepository.InsertProductIntoAnbar(product, count, storeId, stageNum);
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }
    }
}
