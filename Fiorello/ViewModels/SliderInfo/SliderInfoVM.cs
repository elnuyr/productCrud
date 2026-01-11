using System.ComponentModel.DataAnnotations;

namespace Fiorello.ViewModels.SliderInfo
{
    public class SliderInfoVM
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public string SignatureImage { get; set; }
    }
}
