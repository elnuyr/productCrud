using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class SocialMediaViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
