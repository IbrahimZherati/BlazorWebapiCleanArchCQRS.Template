using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth.Interfaces;
using BlazorWebapiCleanArchCQRS.Template.Shared.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Shared.Helpers.ErrorMessages;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;
using System.Net.Http.Json;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth
{
    public class AuthApi : IAuthApi
    {
        private readonly HttpClient http;

        public AuthApi(HttpClient Http)
        {
            http = Http;
        }

        public async Task<Result<UserInfoDTO>> GetUserInfo()
        {
            var result = await http.GetFromJsonAsync<UserInfoDTO>("api/Auth/UserInfo");
            if (result == null)
                return Result<UserInfoDTO>.Failure(AuthErrorMessage.UserCannotFound);

            return Result<UserInfoDTO>.Success(result);
        }

        public async Task<Result> Login(LoginDTO loginDTO)
        {
            var result = await http.PostAsJsonAsync("api/Auth/Login", loginDTO);

            if(!result.IsSuccessStatusCode)
                return Result.Failure(AuthErrorMessage.LoginFailed);

            return Result.Success();


        }

        public async Task<Result> Logout()
        {
            var result = await http.PostAsync("api/Auth/Logout" , null);
            if (!result.IsSuccessStatusCode)
                return Result.Failure(AuthErrorMessage.LogoutFailed);

            return Result.Success();
        }

        public async Task<Result> Register(RegisterDTO registerDTO)
        {
            var result = await http.PostAsJsonAsync("api/Auth/Register", registerDTO);

            if (!result.IsSuccessStatusCode)
                return Result.Failure(AuthErrorMessage.RegisterFailed);

            return Result.Success();
        }
    }
}
