using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Fiorello.ViewModels.Product
{
    public class ProductCreateVM
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public IFormFile? MainImage { get; set; }

        public List<IFormFile>? Photos { get; set; }
    }
}