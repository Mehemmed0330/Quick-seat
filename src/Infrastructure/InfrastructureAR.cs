using AttributeInjection.Markers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;

namespace Infrastructure;

public class InfrastructureAR(IConfiguration config) : AssemblyRegistrator
{
    public override void AddDependenciesManually(IServiceCollection services)
    {
        services.AddScoped<IMinioClient>(s => new MinioClient()
            .WithEndpoint(config["MinIO:BaseUrl"])
            .WithCredentials(config["MinIO:Username"], config["MinIO:Password"])
            .WithSSL(false)
            .Build()
        );
        base.AddDependenciesManually(services);
    }
}