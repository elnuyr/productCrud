using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class SayViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
