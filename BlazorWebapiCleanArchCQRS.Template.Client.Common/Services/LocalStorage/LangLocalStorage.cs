using Blazored.LocalStorage;
using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.App;
using BlazorWebapiCleanArchCQRS.Template.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.LocalStorage
{
    public class LangLocalStorage : ILocalStorage
    {
        private readonly ILocalStorageService local;
        string Langauge = "lang";

        public LangLocalStorage(ILocalStorageService local)
        {
            this.local = local;
        }

        public async Task<string?> Get()
        {
            var lang = await local.GetItemAsStringAsync(Langauge);

            if (lang != null && lang == Lang.EN.ToString())
            {
                return Lang.EN.ToString();
            }
            else if (lang != null && lang == Lang.AR.ToString())
            {
                return Lang.AR.ToString();
            }

            return null;
           
        }

    

        public async Task Set(string value)
        {
            await local.SetItemAsStringAsync(Langauge, value.ToString());
        }

      
    }
}
