using System.Windows.Controls;
using Logic;

namespace Windows.Controls
{
    /// <summary>
    /// Interaction logic for AppTable.xaml
    /// </summary>
    public partial class AppTable : UserControl
    {
        public AppTable()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
