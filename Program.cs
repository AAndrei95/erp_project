using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Services;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Digital_Shop_Software.Data;

namespace Digital_Shop_Software
{
    internal static class Program
    {
        internal static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main(string[] args)
        {
            string logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DigitalShopSoftware",
                "Logs");

            Directory.CreateDirectory(logDirectory);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    Path.Combine(logDirectory, "erp-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    shared: true)
                .CreateLogger();

            var services = new ServiceCollection();

            services.AddLogging(logging =>
                logging.AddSerilog(Log.Logger, dispose: false));

            services.AddTransient<CustomerService>(provider =>
                new CustomerService(
                    new CustomerRepository(),
                    new UserRepository(),
                    provider.GetRequiredService<
                        Microsoft.Extensions.Logging.ILogger<CustomerService>>()));

            services.AddTransient<SupplierService>(provider =>
                new SupplierService(
                    new SupplierRepository(),
                    provider.GetRequiredService<
                        Microsoft.Extensions.Logging.ILogger<SupplierService>>()));

            services.AddTransient<OrderService>(provider =>
                new OrderService(
                    new OrderRepository(),
                    provider.GetRequiredService<
                        Microsoft.Extensions.Logging.ILogger<OrderService>>()));

            services.AddTransient<ProductService>(provider =>
                new ProductService(
                    new ProductRepository(),
                    new UserRepository(),
                    provider.GetRequiredService<
                        Microsoft.Extensions.Logging.ILogger<ProductService>>()));

            services.AddTransient<UserService>(provider =>
                new UserService(
                    new UserRepository(),
                    provider.GetRequiredService<
                        Microsoft.Extensions.Logging.ILogger<UserService>>()));

            using var serviceProvider = services.BuildServiceProvider();
            ServiceProvider = serviceProvider;

            try
            {
                Log.Information("Application starting");

                Database.InitializeDatabase();

                ApplicationConfiguration.Initialize();

                Application.SetUnhandledExceptionMode(
                    UnhandledExceptionMode.CatchException);

                Application.ThreadException += (sender, e) =>
                {
                    Log.Error(e.Exception, "Unhandled UI thread exception");

                    MessageBox.Show(
                        "An unexpected error occurred. Please check the application logs.",
                        "Application Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                };

                AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                {
                    if (e.ExceptionObject is Exception ex)
                    {
                        Log.Fatal(ex, "Unhandled non-UI thread exception");
                    }
                    else
                    {
                        Log.Fatal(
                            "Unhandled non-UI exception: {ExceptionObject}",
                            e.ExceptionObject);
                    }
                };

                System.Windows.Forms.Application.Run(new Login());

                Log.Information("Application closed normally");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");

                MessageBox.Show(
                    "An unexpected error occurred. Please check the application logs.",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
