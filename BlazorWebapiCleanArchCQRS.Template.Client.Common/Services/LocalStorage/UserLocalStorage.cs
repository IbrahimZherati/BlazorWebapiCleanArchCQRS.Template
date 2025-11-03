using Blazored.LocalStorage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.LocalStorage
{
    public class UserLocalStorage : ILocalStorage
    {
        private readonly ILocalStorageService local;
        string UserId = "user-id";

        public UserLocalStorage(ILocalStorageService local)
        {
            this.local = local;
        }

        public async Task<string?> Get()
        {
            var userId = await local.GetItemAsStringAsync(UserId);
            if (userId != null)
            {
                return userId;
            }

            return null;
        }


        public async Task Set(string userId)
        {
            await local.SetItemAsStringAsync(UserId, userId);
        }
    }
}
