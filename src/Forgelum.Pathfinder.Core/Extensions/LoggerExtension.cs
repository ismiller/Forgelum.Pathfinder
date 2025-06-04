using Microsoft.Extensions.Logging;
using System;

namespace Forgelum.Pathfinder.Core.Extensions;

internal static class LoggerExtension
{
    public static void WriteIf<T>(
        this ILogger<T>? logger,
        Func<bool>? predicate,
        Action<ILogger<T>>? actionIfTrue,
        Action<ILogger<T>>? actionIfFalse)
    {
        ArgumentNullException.ThrowIfNull(logger, nameof(logger));
        ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
        ArgumentNullException.ThrowIfNull(actionIfTrue, nameof(actionIfTrue));
        ArgumentNullException.ThrowIfNull(actionIfFalse, nameof(actionIfFalse));


        bool result = predicate.Invoke();
        Action<ILogger<T>> action = result ? actionIfTrue : actionIfFalse;

        action.Invoke(logger);
    }

    public static void WriteIf<T>(
    this ILogger<T>? logger,
    bool predicate,
    Action<ILogger<T>>? actionIfTrue,
    Action<ILogger<T>>? actionIfFalse)
    {
        ArgumentNullException.ThrowIfNull(logger, nameof(logger));
        ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));
        ArgumentNullException.ThrowIfNull(actionIfTrue, nameof(actionIfTrue));
        ArgumentNullException.ThrowIfNull(actionIfFalse, nameof(actionIfFalse));

        Action<ILogger<T>> action = predicate ? actionIfTrue : actionIfFalse;

        action.Invoke(logger);
    }
}
