using PresentationLayer.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BusinessLayer.Services.Doctors;
using DataAccessLayer.Repositories.Doctors;
using DataAccessLayer.DbConnection;

namespace PresentationLayer
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var host = CreateHostBuilder().Build();
            ServiceProvider = host.Services;

            Application.Run(ServiceProvider.GetRequiredService<MainForm>());
        }

        public static IServiceProvider ServiceProvider { get; private set; }

        private static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    //Form
                    services.AddTransient<MainForm>();
                    services.AddTransient<DoctorForm>();
                    services.AddTransient<PatientForm>();

                    //Services from business layer
                    services.AddScoped<IDoctorService, DoctorService>();

                    //Repsoitories from Data Layer
                    services.AddScoped<IDoctorRepository, DoctorRepository>();

                    //Database connection service
                    services.AddSingleton<ISqlDataAccess, SqlDataAccess>();



                });
        }
    }
}
