using Avalonia.Controls;
using CinemaProjectt.ViewModels;

namespace CinemaProjectt.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}