using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BlazorWebapiCleanArchCQRS.Template.Application.DTOs.AuthDTOs;

namespace BlazorWebapiCleanArchCQRS.Template.Application.Services.Auth.Queries.GetUserInfo
{
    public class GetUserQuery : IRequest<UserInfoDTO>
    {
        public ClaimsPrincipal user { get; set; } = null!;
    }
}
