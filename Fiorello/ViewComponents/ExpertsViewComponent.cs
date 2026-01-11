using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class ExpertsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
