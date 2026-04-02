using System.Windows.Controls;
using Logic;

namespace Windows.Controls
{
    /// <summary>
    /// Interaction logic for AppTable.xaml
    /// </summary>
    public partial class OperationsTable : UserControl
    {
        public OperationsTable()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
