using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth.Interfaces;
using BlazorWebapiCleanArchCQRS.Template.Shared.DTOs.AuthDTOs;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Auth
{
    public class IdentityAuthenticationStateProvider : AuthenticationStateProvider
    {
        private UserInfoDTO _userInfoCache;
        private readonly IAuthApi _authorizeApi;

        public IdentityAuthenticationStateProvider(IAuthApi authorizeApi)
        {
            _authorizeApi = authorizeApi;
        }

        public async Task Login(LoginDTO loginParameters)
        {
            await _authorizeApi.Login(loginParameters);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public async Task Register(RegisterDTO registerParameters)
        {
            await _authorizeApi.Register(registerParameters);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public async Task Logout()
        {
            await _authorizeApi.Logout();
            _userInfoCache = null;
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        private async Task<UserInfoDTO> GetUserInfo()
        {
            if (_userInfoCache != null && _userInfoCache.IsAuthenticated)
                return _userInfoCache;

            var result = await _authorizeApi.GetUserInfo();

            if (result.IsSuccess && result.Value != null)
            {
                _userInfoCache = result.Value;
                return _userInfoCache;
            }

            return new UserInfoDTO { IsAuthenticated = false }; // fallback
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {

            var identity = new ClaimsIdentity();
            try
            {
                var userInfo = await GetUserInfo();
                if (userInfo.IsAuthenticated)
                {

                    var claims = new[] { new Claim(ClaimTypes.Name, userInfo.UserName) }
                        .Concat(userInfo.ExposedClaims.Select(c => new Claim(c.Key, c.Value))).ToList();

                    var roles = userInfo.Json;
                    var rolesString = JsonSerializer.Deserialize<string[]>(roles);
                    foreach (var role in rolesString)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    identity = new ClaimsIdentity(claims, "Server authentication");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("Request failed:" + ex.ToString());
            }

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
    }
}
