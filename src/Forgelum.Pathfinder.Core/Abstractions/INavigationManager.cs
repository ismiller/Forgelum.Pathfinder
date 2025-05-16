using Forgelum.Pathfinder.Core.Abstractions.Displays;
using Forgelum.Pathfinder.Core.Events;
using System;

namespace Forgelum.Pathfinder.Core.Abstractions;

public interface INavigationManager
{
    /// <summary>
    /// Событие, инициируемое после завершения навигации.
    /// </summary>
    event EventHandler<NavigationEventArgs> Navigated;

    /// <summary>
    /// Выполняет навигацию на указанную страницу.
    /// </summary>
    /// <remarks>
    /// Обработка опций навигации будут произведена после завершения навигации.
    /// </remarks>
    void NavigateTo(Type viewModelType, INavigationMessage? message);

    /// <summary>
    /// Выполняет навигацию на указанную страницу.
    /// </summary>
    /// <remarks>
    /// Обработка опций навигации будут произведена после завершения навигации.
    /// </remarks>
    void NavigateTo(Type viewModelType, string routeKey, INavigationMessage? message);
}