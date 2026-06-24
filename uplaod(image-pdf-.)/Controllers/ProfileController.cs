using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using uplaod_image_pdf_._.DTOs;
using uplaod_image_pdf_._.Model;
using uplaod_image_pdf_._.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace uplaod_image_pdf_._.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService profileService;

        public ProfileController(IProfileService profileService)
        {
            this.profileService = profileService;
        }

        [HttpGet("{profileId}")]
        public async Task<IActionResult> GetProfile(int profileId)
        {
            var profile = await profileService.GetProfileAsync(profileId);
            if (profile == null)
            {
                return NotFound("User Not Found");
            }

            return Ok(profile);
        }


        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> CreateProfile([FromBody] CreateProfileDTO profileDTO)
        {
            var Profile = await profileService.CreateProfileAsync(profileDTO);
            return CreatedAtAction(
                    nameof(GetProfile),
                    new { profileId = Profile.Id },
                     Profile);
        }

        [HttpPost("{profileId}/photo")]
        public async Task<IActionResult> UploadPhoto(int profileId, [FromForm] UploadProfilePhotoDto dto)
        {
            var result = await profileService.UploadProfilePhototAsync(profileId, dto);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(new {result , Message = "Photo uploaded successfully" });
        }


        [HttpDelete("{profileId}/photo")]
        public async Task<IActionResult> DeletePhoto(int profileId)
        { 
           var result = await profileService.DeletePhotoAsync(profileId);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{profileId}")]
        public async Task<IActionResult> UpdateProfile(int profileId, [FromBody] UpdateProfileDTO profileDTO)
        {
            var Updatedprofile = await profileService.UpdateProfileAsync(profileId, profileDTO);
            if (Updatedprofile is null)
            {
                return NotFound(Updatedprofile.Result);
            }

            return Ok(Updatedprofile);
        }

        [HttpDelete("{profileId}")]
        public async Task<IActionResult> DeleteProfile(int profileId)
        {
            var deleted = await profileService.DeleteProfileAsync(profileId);
            if (deleted is null)
            {
                return NotFound(deleted.Result);
            }

            return NoContent();
        }
    }
}
