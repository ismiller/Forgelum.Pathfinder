using System.Windows;
using System.Windows.Media;

namespace Forgelum.Pathfinder.Wpf.Extensions;

internal static class VisualTreeExtension
{
    internal static IEnumerable<T> FindChildren<T>(this DependencyObject parent) where T : DependencyObject
    {
        if (parent is null)
        {
            return [];
        }

        List<T> resultFoundChildren = [];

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