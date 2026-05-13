using Microsoft.UI.Xaml;
using PracticeWork8.ViewModels;

namespace PracticeWork8;

public partial class App : Application
{
    private Window? m_window;

    public static MainViewModel ViewModel { get; } = new MainViewModel();

    public App()
    {
        this.InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        m_window = new MainWindow();
        m_window.Activate();
    }
}