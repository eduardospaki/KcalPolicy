using KcalPolicy.AI;
using KcalPolicy.UI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KcalPolicy.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly KcalService kcalService;

        public HomeController()
        {
            kcalService = new KcalService();
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Upload(IFormFile picture)
        {
            if (picture == null || picture.Length <= 0)
                return RedirectToAction("Index");

            //var fileName = Path.GetFileName(picture.FileName);

            // -> it would be good resize the image to speedup and avoid consume excessive tokens
            var result = await kcalService.GetJsonResponseAsync(picture.FileToByteArray(), picture.ContentType);

            return View(result);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
