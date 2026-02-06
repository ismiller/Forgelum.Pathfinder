using Microsoft.Extensions.Options;

namespace Forgelum.Pathfinder.Wpf.Options;

public class WindowOptions : IOptions<WindowOptions>
{
    public string Title { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int MinWidth { get; set; }
    public int MinHeight { get; set; }
    public int MaxWidth { get; set; }
    public int MaxHeight { get; set; }
    public bool ExtendsContentIntoTitleBar { get; set; }
    public bool Transparent { get; set; }
    public bool DisableResize { get; set; }

    public WindowOptions Value => this;
}
