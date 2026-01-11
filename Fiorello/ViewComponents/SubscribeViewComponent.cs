using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class SubscribeViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }


    }
}
