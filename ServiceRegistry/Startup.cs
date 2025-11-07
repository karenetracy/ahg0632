using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceRegistry.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System.Threading;

namespace ServiceRegistry
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddSingleton<IStorageClient>(new FileStorageClient(@".\content\registrations.json"));
            services.AddTransient<IRegistrationsRepository, RegistrationsRepository>();

            var retryOptions = Configuration.GetSection("Policies:RetryPattern").Get<PolicyOptions>();
            
            services.AddSingleton<IAsyncPolicy>(Policy
                .TimeoutAsync(TimeSpan.FromMilliseconds(retryOptions.TimeoutMs), TimeoutStrategy.Pessimistic)
                    .WrapAsync(
                        Policy.Handle<Exception>()
                            .RetryAsync(retryOptions.RetryCount)
                    ));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
