using AttributeInjection.Markers;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using AtomCore.i18n;
using AtomCore.JWT;
using AtomCore.Validation;
using MediatR;
using Newtonsoft.Json.Serialization;
using Minio;
using Microsoft.Extensions.Configuration;

namespace Application;

public class ApplicationAR(IConfiguration config) : AssemblyRegistrator
{
    public override void AddDependenciesManually(IServiceCollection services)
    {
        services.AddMediatR(conf => conf.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());


    }
}