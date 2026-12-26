using Microsoft.AspNetCore.Mvc;

namespace GeoStation.Features.Map {
    public class MapController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}
