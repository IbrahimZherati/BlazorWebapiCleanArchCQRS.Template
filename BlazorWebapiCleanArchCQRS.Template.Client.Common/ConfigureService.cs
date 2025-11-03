
using AKSoftware.Localization.MultiLanguages;
using AKSoftware.Localization.MultiLanguages.Blazor;
using Blazored.LocalStorage;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Auth.Interfaces;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library.interfaces;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.App;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Auth;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.LocalStorage;
using BlazorWebapiCleanArchCQRS.Template.Shared.Enum;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common
{
    public static class ConfigureService
    {
        public static IServiceCollection AddClientComponentsServices(this IServiceCollection services)
        {

            #region Auth
            services.AddOptions();
            services.AddAuthorizationCore();
            services.AddScoped<IdentityAuthenticationStateProvider>();
            services.AddScoped<AuthenticationStateProvider>(s => s.GetRequiredService<IdentityAuthenticationStateProvider>());
            services.AddScoped<IAuthApi, AuthApi>();
            #endregion

            services.AddRadzenComponents();
            services.AddScoped<AppService>();


            #region LocalStorage
            services.AddBlazoredLocalStorage();
            services.AddScoped<UserLocalStorage>();
            services.AddScoped<LangLocalStorage>();
            services.AddScoped<IGetCountryJson, GetCountryJson>();
            services.AddScoped<IAppService, AppService>();
            #endregion
            services.AddLanguageContainer(Assembly.GetExecutingAssembly(), CultureInfo.GetCultureInfo("en-US"));

        

            return services;
        }
    }
}
