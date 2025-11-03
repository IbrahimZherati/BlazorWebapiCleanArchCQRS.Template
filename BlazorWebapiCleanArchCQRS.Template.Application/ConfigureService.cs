using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BlazorWebapiCleanArchCQRS.Template.Application
{
    public static class ConfigureService
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection services)
        {
            

            services.AddMediatR(Assembly.GetExecutingAssembly());

            MapsterConfiguration.RegisterMappings();

            return services;
        }
    }
}
