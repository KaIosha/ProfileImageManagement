namespace uplaod_image_pdf_._.DTOs
{
    public class ProfileResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        public string Result { get; set; }
        public bool status { get; set; }
    }
}
