using LabFileWPF.ViewModel;
using System.Windows;

namespace LabFileWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(); // подключаем ViewModel
        }
    }
}