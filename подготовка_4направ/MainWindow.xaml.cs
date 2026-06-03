using System.Windows;
using МоеПриложение.Представления;

namespace МоеПриложение
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ГлавноеОкноViewModel();
        }
    }
}