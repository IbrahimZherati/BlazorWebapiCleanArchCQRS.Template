using MediatR;
using BlazorWebapiCleanArchCQRS.Template.Domain.Interfaces.AppUsers;
using BlazorWebapiCleanArchCQRS.Template.Shared.Helpers.ErrorMessages;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;

namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Logout
{
    internal class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
    {
        private readonly IAppUserRepository appUserRepository;

        public LogoutCommandHandler(IAppUserRepository appUserRepository)
        {
            this.appUserRepository = appUserRepository;
        }
        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await appUserRepository.SignOutAsync();
            }
            catch
            {
                return Result.Failure(AuthErrorMessage.LogoutFailed);
            }
            return Result.Success();
        }
    }
}
