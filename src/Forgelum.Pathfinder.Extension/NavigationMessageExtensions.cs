using Forgelum.Pathfinder.Core.Abstractions;
using Forgelum.Pathfinder.Core.Exceptions;
using System;

namespace Forgelum.Pathfinder.Extension;

public static class NavigationMessageExtensions
{
    public static T GetMessageData<T>(this INavigationArgs? args)
    {
        ArgumentNullException.ThrowIfNull(args, nameof(args));
        ArgumentNullException.ThrowIfNull(args.Message, nameof(args.Message));

        return args.Message.NavigationData is T data 
            ? data : throw new ExtractNavigationMessageException("Ошибка получения навигационных данных.");
    }
}
