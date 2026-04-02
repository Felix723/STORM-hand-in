using System.Windows.Controls;
using Logic;

namespace Windows.Controls
{
    /// <summary>
    /// Interaction logic for TableTitle.xaml
    /// </summary>
    public partial class PageTitle : UserControl
    {
        public PageTitle()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
