using Forgelum.Pathfinder.Wpf.Components;


namespace Forgelum.Pathfinder.Wpf.Example;

public sealed partial class ChildView : PathfinderPage
{
    public ChildView()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (ViewModel is ChildPresenter presenter)
            presenter.CloseWindow();
    }
}
