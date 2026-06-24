using uplaod_image_pdf_._.DTOs;

namespace uplaod_image_pdf_._.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileResponseDTO> CreateProfileAsync(CreateProfileDTO profileDTO);
        Task<ProfileResponseDTO> UpdateProfileAsync(int profileId, UpdateProfileDTO profileDTO);
        Task<ProfileResponseDTO> DeleteProfileAsync(int profileId);
        Task<ServiceResult> UploadProfilePhototAsync(int profileId, UploadProfilePhotoDto dto);
        Task<ProfileResponseDTO> GetProfileAsync(int profileId);
        void DeleteImageFile(string? imageUrl);
        Task<bool> DeletePhotoAsync(int profileId);

    }
}
