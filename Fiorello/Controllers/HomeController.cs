using System.Diagnostics;
using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels;
using Fiorello.ViewModels.Blog;
using Fiorello.ViewModels.Expert;
using Fiorello.ViewModels.Slider;
using Fiorello.ViewModels.SliderInfo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Controllers
{
    public class HomeController : Controller
    {
     


        public async Task<IActionResult>  Index()
        {
            return View();
        }

       
    }
}
