using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Shared.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;


namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth.Interfaces
{
    public interface IAuthApi
    {
        Task<Result> Login(LoginDTO loginDTO);

        Task<Result> Register(RegisterDTO registerDTO);

        Task<Result> Logout();

        Task<Result<UserInfoDTO>> GetUserInfo();
    }
}
