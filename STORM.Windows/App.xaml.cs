using System.Windows;
using Logic;
using Domain.Interfaces;
//using Infrastructure.STORM.Windows.Services;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Mock.Services;

namespace STORM.Windows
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
