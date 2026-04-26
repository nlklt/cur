using System.Windows;
using ElectronicLibrary.ViewModels;

namespace ElectronicLibrary;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
