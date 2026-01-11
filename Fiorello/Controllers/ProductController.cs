using Fiorello.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Fiorello.Controllers
{
    public class ProductController(IProductService _service) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var products = await _service.GetAllAsync();
            return View(products);
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();


            var product = await _service.GetByIdAsync(id);

            return View(product);
        }
    }
}
