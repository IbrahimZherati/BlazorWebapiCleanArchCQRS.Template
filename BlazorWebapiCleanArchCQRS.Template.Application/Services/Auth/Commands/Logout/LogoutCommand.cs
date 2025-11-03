using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlazorWebapiCleanArchCQRS.Template.Shared.Results;

namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Commands.Logout
{
    public class LogoutCommand : IRequest<Result>
    {
    }
}
