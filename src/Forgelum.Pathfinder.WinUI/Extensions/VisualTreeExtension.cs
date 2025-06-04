using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace Forgelum.Pathfinder.WinUI.Extensions;

internal static class VisualTreeExtension
{
    internal static IEnumerable<T> FindChildren<T>(this DependencyObject parent) where T : DependencyObject
    {
        if (parent is null)
        {
            return Enumerable.Empty<T>();
        }

        List<T> resultFoundChildren = new();

        int childrenCount = VisualTreeHelper.GetChildrenCount(parent);

        for (int childrenIndex = 0; childrenIndex < childrenCount; childrenIndex++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(parent, childrenIndex);

            if (child is T foundChild)
            {
                resultFoundChildren.Add(foundChild);
            }

            IEnumerable<T> foundChildren = child.FindChildren<T>();
            if (foundChildren.Any())
            {
                resultFoundChildren.AddRange(foundChildren);
            }
        }

        return resultFoundChildren;
    }
}