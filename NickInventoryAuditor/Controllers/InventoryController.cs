using Microsoft.AspNetCore.Mvc;

namespace NickInventoryAuditor.Controllers
{
    public class InventoryController : Controller
    {
        [HttpGet]
        public IActionResult Index(int warehouseId, int stageNumber)
        {
            return View();
        }

        [Route("/PreInventory")]
        public IActionResult PreInventory()
        {
            return View();
        }
    }
}
