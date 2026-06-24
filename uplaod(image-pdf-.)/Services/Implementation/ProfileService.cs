using Azure.Core;
using Microsoft.AspNetCore.Http;
using uplaod_image_pdf_._.DTOs;
using uplaod_image_pdf_._.Model;
using uplaod_image_pdf_._.Model.Data;
using uplaod_image_pdf_._.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace uplaod_image_pdf_._.Services.Implementation
{
    public class ProfileService : IProfileService
    {
        private readonly ProfileDbContext _context;
        

        public ProfileService(ProfileDbContext context)
        {
            this._context = context;
           
        }
        public async Task<ProfileResponseDTO> CreateProfileAsync(CreateProfileDTO profileDTO)
        {
            var NewProfile = new Profile
            {
                Name = profileDTO.Name,
                Description = profileDTO.Description,
            };

            await _context.profiles.AddAsync(NewProfile);
            await _context.SaveChangesAsync();

          
            return new ProfileResponseDTO
            {
                Id = NewProfile.Id,
                Name = NewProfile.Name,
                Description = NewProfile.Description,
                ImageUrl = NewProfile.ImageUrl
                
            };
        }

         public async Task<ServiceResult> UploadProfilePhototAsync(int profileId, UploadProfilePhotoDto dto)
        {
            var profile = await _context.profiles.FindAsync(profileId);
            if (profile == null) return new ServiceResult
            {
                Message = "User Not Found"
            };


            if (dto.Photo == null || dto.Photo.Length == 0)
                return new ServiceResult
                {
                    Message = "No Photo Uploaded"
                };

            var allowedExtensions = new[]
            {
                 ".jpg",
                 ".jpeg",
                 ".png"
            };

            // to check the extension for the file
            var extension = Path.GetExtension(dto.Photo.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only JPG, JPEG and PNG files are allowed."
                };
            }

            const long maxSize = 5 * 1024 * 1024;
            if (dto.Photo.Length > maxSize)
            {
                throw new Exception("File size exceeds 5 MB.");
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            DeleteImageFile(profile.ImageUrl);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.Photo.CopyToAsync(stream);
            }
            profile.ImageUrl = $"/uploads/{fileName}";
            

            await _context.SaveChangesAsync();
            return new ServiceResult 
            {
                Success = true,
                Message = "Uploaded Done Correctly"
            };

        }


        public void DeleteImageFile(string? imageUrl)
        {
            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                var imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    imageUrl.TrimStart('/'));

                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }
        }

        public async Task<bool> DeletePhotoAsync(int profileId)
        {
            var profile = await _context.profiles.FindAsync(profileId);
            if (profile is null)
            {
                return false;
            }

            DeleteImageFile(profile?.ImageUrl);
            profile.ImageUrl = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ProfileResponseDTO> DeleteProfileAsync(int profileId)
        {
            var profile = await _context.profiles.FindAsync(profileId);
            if (profile is null) return new ProfileResponseDTO {status = false, Result = "User Not Found" };
            
            DeleteImageFile(profile.ImageUrl);
            _context.profiles.Remove(profile);
            await _context.SaveChangesAsync();
            return new ProfileResponseDTO { 
                 Result = "Deleted Sucessfully",
            };
        }

        public async Task<ProfileResponseDTO> GetProfileAsync(int profileId)
        {

            var profile = await _context.profiles.FindAsync(profileId);
            if (profile is null) return null; // apply here with one way instead of use service result class
            

            return new ProfileResponseDTO
            {
                Id = profile.Id,
                Name = profile.Name,
                Description = profile.Description,
                ImageUrl = profile.ImageUrl
            };
        }

        public async Task<ProfileResponseDTO> UpdateProfileAsync(int profileId, UpdateProfileDTO profileDTO)
        {
            var profile = await _context.profiles.FindAsync(profileId);
            if (profile is null) return new ProfileResponseDTO { Result = "User Not Found" }; // apply here with one way instead of use service result class


            if (!string.IsNullOrWhiteSpace(profileDTO.Name))
            {
                profile.Name = profileDTO.Name;
            }

            if (!string.IsNullOrWhiteSpace(profileDTO.Description))
            {
                profile.Description = profileDTO.Description;
            }

            await _context.SaveChangesAsync();
            return new ProfileResponseDTO
            {
                Id = profile.Id,
                Name = profile.Name,
                Description = profile.Description,
                ImageUrl = profile.ImageUrl
            };
        }

       
    }
}
