using System.ComponentModel.DataAnnotations;

namespace uplaod_image_pdf_._.Model
{
    public class Profile
    {
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; } = string.Empty;
        [Required]
        public required string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; } = null;
    }
}
