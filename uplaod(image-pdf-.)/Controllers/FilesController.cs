using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace uplaod_image_pdf_._.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var allowedExtensions = new[]
            {
                 ".jpg",
                 ".jpeg",
                 ".png"
            };

            // to check the extension for the file
            var extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Only JPG and PNG are allowed.");
            }


            //to check the size of the file
            const long maxSize = 5 * 1024 * 1024;
            if (file.Length > maxSize)
            {
                return BadRequest("File size exceeds 5 MB.");
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName =$"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

           await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var fileUrl =$"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

            return Ok(new {
                FileName = fileName,
                FileUrl = fileUrl,
                Size = file.Length
            });
        }
    }
}


