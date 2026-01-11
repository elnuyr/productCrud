using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Fiorello.ViewModels.Product
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public IFormFile? MainImage { get; set; }
        public string? ExistingImage { get; set; }
        public List<IFormFile>? Photos { get; set; }
    }
}