using System.ComponentModel.DataAnnotations;

namespace uplaod_image_pdf_._.DTOs
{
    public class CreateProfileDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
