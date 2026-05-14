using System.Windows;
using Logic;


namespace STORM.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContextChanged += (_, _) => {
                /* Handle DataContextChanged event */
               var viewModel = DataContext as MainViewModel;
                if (viewModel == null) {
                    MessageBox.Show("No vm.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                } 
               if(viewModel.ErrorState)
               {
                   // Handle error state
                   MessageBox.Show("An error occurred while fetching data. Restart the app", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                   return;  
               }
            };  
        }
    }
}