namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Library.Models.Tables
{
    public class ApiDataResponse<TValue>
    {
        public int Count { get; set; }
        public List<TValue>? Data { get; set; }
    }
}
