using System.Windows;

namespace WpfApp4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CounterData _counterView = new();


        public MainWindow()
        {
            InitializeComponent();

            DataContext = _counterView;
        }
    }
}