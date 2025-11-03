using AKSoftware.Localization.MultiLanguages;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.LocalStorage;
using BlazorWebapiCleanArchCQRS.Template.Shared.Enum;
using Radzen;
using System.Globalization;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.App
{
    public class AppService : IAppService
    {
        private readonly UserLocalStorage userLocal;
        private readonly LangLocalStorage langLocal;
        private readonly ThemeService themeService;
        private readonly ILanguageContainerService langApp;

        public string? userId { get; set; }
        public Lang lang { get; set; } = Lang.EN;

        public string direction => lang == Lang.EN
            ? "ltr"
            : "rtl";

        public CultureInfo Culture => lang == Lang.EN
            ? CultureInfo.GetCultureInfo("en-US")
            : CultureInfo.GetCultureInfo("ar-EG");


        public AppService(UserLocalStorage userLocal , LangLocalStorage langLocal , ThemeService themeService , ILanguageContainerService langApp)
        { 
            this.userLocal = userLocal;
            this.langLocal = langLocal;
            this.themeService = themeService;
            this.langApp = langApp;
        }


        public async Task Start()
        {
            userId = await userLocal.Get();
            await SetAppLangauge();
            themeService.SetRightToLeft(lang == Lang.AR);
        }

        async Task SetAppLangauge()
        {
            string? result = await langLocal.Get();

            if(result == null)
            {
                await langLocal.Set(Lang.EN.ToString());
                lang = Lang.EN;
                langApp.SetLanguage(CultureInfo.GetCultureInfo("en-US"));
                return;
            }

            if(result == Lang.EN.ToString())
            {
                lang = Lang.EN;
                langApp.SetLanguage(CultureInfo.GetCultureInfo("en-US"));
            }
            else if(result == Lang.AR.ToString())
            {
                lang = Lang.AR;
                langApp.SetLanguage(CultureInfo.GetCultureInfo("ar-EG"));
            }

            

        }

        public async Task ChangeLangauge()
        {
            if (lang == Lang.EN)
            {
                await langLocal.Set(Lang.AR.ToString());
            }
            else
            {
                await langLocal.Set(Lang.EN.ToString());
            }
            await SetAppLangauge();
            themeService.SetRightToLeft(lang != Lang.AR);
           

        }


    }
}
