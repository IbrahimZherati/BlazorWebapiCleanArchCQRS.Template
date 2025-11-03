using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.Shared;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;


namespace BlazorWebapiCleanArchCQRS.Template.Client.Common.Services.Api.Library.interfaces
{
    public interface IDataGetService<T>
    {
        Task<Result<DataResponse<T>>> GetData(DataRequest dataTableRequest);


    }
}
