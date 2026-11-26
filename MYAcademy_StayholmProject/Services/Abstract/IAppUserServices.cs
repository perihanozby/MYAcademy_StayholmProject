using MYAcademy_StayholmProject.Dtos.AppUserDtos;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IAppUserServices
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);

        Task DeleteAppUserAsync(string id);
        Task<GetByIdAppUserDto> GetAppUserByIdAsync(string id);
        

    }
}
