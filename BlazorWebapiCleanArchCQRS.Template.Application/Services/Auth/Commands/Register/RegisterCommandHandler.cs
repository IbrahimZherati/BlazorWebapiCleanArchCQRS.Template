using MediatR;
using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Login;
using BlazorWebapiCleanArchCQRS.Template.Shared.Helpers.ErrorMessages;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;
using BlazorWebapiCleanArchCQRS.Template.Domain.Interfaces.AppUsers;


namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Register
{
    
    internal class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result>
    {
        private readonly IAppUserRepository appUserRepository;
        private readonly IMediator mediator;

        public RegisterCommandHandler(IAppUserRepository appUserRepository , IMediator mediator)
        {
            this.appUserRepository = appUserRepository;
            this.mediator = mediator;
        }
        public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            #region Register
            var registerDTO = request.registerDTO;

            var newUser = new AppUser
            {
                Email = registerDTO.Email,
                UserName = registerDTO.Email
            };

            var result = await appUserRepository.CreateAsync(newUser, registerDTO.Password);

            if (!result.Succeeded)
                return Result.Failure(AuthErrorMessage.RegisterFailed);
            #endregion

            #region Login
            var newLogin = new LoginDTO
            {
                Email = registerDTO.Email,
                Password = registerDTO.Password,
            };


            try
            {
                await appUserRepository.SignInAsync(newUser, newLogin.RememberMe);
            }
            catch
            {
                return Result.Failure(AuthErrorMessage.LoginFailed);
            }
            #endregion


            return Result.Success();
        }
    }
}
