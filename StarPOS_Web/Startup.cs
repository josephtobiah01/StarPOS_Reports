using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StarPOS_Web.Data;
using BoldReports.Web.Data;
using BoldReports.Web;
using StarPOS_Web.Services;

namespace StarPOS_Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            Bold.Licensing.BoldLicenseProvider.RegisterLicense("ANmSE7OPXuU2NpV8IdRXWhs8PKC/Yikn/1IRJMM1tHg=");

            services.AddRazorPages();
            services.AddServerSideBlazor();
            services.AddSingleton<WeatherForecastService>();
            services.AddSingleton<ReportParameterService>();
            services.AddControllers().AddNewtonsoftJson();
            //ReportConfig.DefaultSettings = new ReportSettings();
            //// Assuming RegisterExtensions is an extension method, add the appropriate using directive
            //ReportConfig.DefaultSettings.RegisterExtensions(
            //    new List<string>
            //    {
            //        "BoldReports.Data.WebData",
            //        "BoldReports.Data.PostgreSQL"
            //    });
            ReportConfig.DefaultSettings = new ReportSettings().RegisterExtensions(new List<string> {"BoldReports.Data.WebData",
                                                                                        "BoldReports.Data.PostgreSQL",
                                                                                        "BoldReports.Data.Csv"});
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
            }


            app.UseStaticFiles();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}

// Assuming RegisterExtensions is an extension method, add the appropriate using directive
public static class ReportSettingsExtensions
{
    public static ReportSettings RegisterExtensions(this ReportSettings settings, List<string> extensions)
    {
        // Implementation of RegisterExtensions method
        return settings;
    }
}
