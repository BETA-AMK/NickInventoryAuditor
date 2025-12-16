using Microsoft.AspNetCore.Mvc;
using NickInventoryAuditor.DataAccess.Models;
using NickInventoryAuditor.DataAccess.Repositories;

namespace NickInventoryAuditor.Controllers
{
    public class PreviewController : Controller
    {
        private IProductRepository _productRepository;

        public PreviewController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index(int store)
        {
            return View(store);
        }

        [Route("/SelectStore")]
        public IActionResult SelectStore()
        {
            var stores = _productRepository.GetAllStores();
            return View(stores);
        }

        //public JsonResult GetProduct(long code, int storeId, int stageNumber)
        //{
        //    try
        //    {
        //        Product? product = _productRepository.GetProductById(code, storeId);

        //        if (product != null) return Json(new { success = true, content = product });
        //        else return Json(new { success = false, message = "Product not found!" });
        //    }
        //    catch
        //    {
        //        return Json(new { success = false, message = "Error occured while processing request!" });
        //    }
        //}
    }
}
