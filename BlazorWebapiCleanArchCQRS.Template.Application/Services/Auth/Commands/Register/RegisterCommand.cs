using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;
using BlazorWebapiCleanArchCQRS.Template.Shared.DTOs.AuthDTOs;

namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Register
{
    public class RegisterCommand : IRequest<Result>
    {
        public RegisterDTO registerDTO { get; set; } = null!;
    }
}
