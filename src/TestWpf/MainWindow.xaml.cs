using System.Windows.Input;

namespace TestWpf;

public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();

        MouseLeftButtonDown += MainWindow_MouseLeftButtonDown;
    }

    private void MainWindow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }
}
