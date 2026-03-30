using System.Windows;
using Logic;
using Domain.Interfaces;
using Infrastructure.Windows.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Windows
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // The "Magic": Register the Real Windows version
            // This project MUST reference ProjectName.Infrastructure.Windows
            services.AddSingleton<IDataService, DatabaseService>();

            services.AddTransient<MainViewModel>();

            var serviceProvider = services.BuildServiceProvider();

            var mainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetService<MainViewModel>()
            };
            mainWindow.Show();
        }
    }
    // App.xaml.cs (WPF)

}
