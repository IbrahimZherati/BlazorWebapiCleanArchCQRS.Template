namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.LocalStorage
{
    public interface ILocalStorage 
    {
        Task<string?> Get();
        Task Set(string value);
    }
}
