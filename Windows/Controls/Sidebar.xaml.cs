using System.Windows.Controls;
using Logic;

namespace Windows.Controls
{
    /// <summary>
    /// Interaction logic for Sidebar.xaml
    /// </summary>
    public partial class Sidebar : UserControl
    {
        public Sidebar()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
