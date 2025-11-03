using BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library.interfaces;
using AppComponentLibrary.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library
{
    internal class GetCountryJson : IGetCountryJson
    {
        public Task<List<PhoneDropDown.CountryPhoneOption>> Get()
        {
            throw new NotImplementedException();
        }
    }
}
