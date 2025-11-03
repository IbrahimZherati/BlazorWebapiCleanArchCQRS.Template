using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;

namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Login
{
    public class LoginCommand : IRequest<Result>
    {
        public LoginDTO loginDTO { get; set; } = null!;
    }
}
