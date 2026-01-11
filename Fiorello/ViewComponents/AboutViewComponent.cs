using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class AboutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
