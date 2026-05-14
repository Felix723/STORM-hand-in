using System.Windows;
using Logic;
using Domain.Interfaces;
//using Infrastructure.Windows.Services;
using STORM.Infrastructure.Mock.Services;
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
            //var vm = new MainViewModel(DatabaseService.Instance);
            var vm = new MainViewModel(new MockDatabaseService());
            var mainWindow = new MainWindow
            {
                DataContext = vm
            };
            mainWindow.Show();
        }
    }
    // App.xaml.cs (WPF)

}
