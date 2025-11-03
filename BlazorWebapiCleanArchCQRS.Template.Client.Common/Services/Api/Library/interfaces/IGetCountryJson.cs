using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AppComponentLibrary.Components.PhoneDropDown;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library.interfaces
{
    internal interface IGetCountryJson
    {
        Task<List<CountryPhoneOption>> Get();
    }
}
