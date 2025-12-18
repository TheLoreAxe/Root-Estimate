using Root_Estimate.ViewModels;
using System.Windows;

namespace Root_Estimate.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    // MainWindow.xaml.cs
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;    
        }
    }
}