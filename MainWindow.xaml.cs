using Microsoft.UI.Xaml;
using PracticeWork8.ViewModels;

namespace PracticeWork8;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; } = App.ViewModel;

    public MainWindow()
    {
        this.InitializeComponent();
    }
}