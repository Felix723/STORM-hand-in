using System.Windows.Controls;
using Logic;

namespace Windows.Controls
{
    /// <summary>
    /// Interaction logic for TableTitle.xaml
    /// </summary>
    public partial class TableTitle : UserControl
    {
        public TableTitle()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
