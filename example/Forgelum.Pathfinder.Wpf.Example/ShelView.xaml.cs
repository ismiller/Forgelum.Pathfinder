using Forgelum.MonkeyTask.Presentation.Presentation;
using Forgelum.Pathfinder.Wpf.Components;


namespace Forgelum.Pathfinder.Wpf.Example;

public sealed partial class ShelView : PathfinderPage
{
    public ShelView() : base()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (ViewModel is ShelPresenter presenter)
            presenter.OpenChildWindow();
    }
}
