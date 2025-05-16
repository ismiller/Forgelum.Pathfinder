namespace Forgelum.Pathfinder.Core.Abstractions.Components;

public interface IViewObserverCaller
{
    /// <summary>
    /// Вызывает событие в момент создания представления.
    /// </summary>
    void ViewCreated();

    /// <summary>
    /// Вызывает событие в момент начала смены представления.
    /// </summary>
    void ViewLeave();

    /// <summary>
    /// Вызывает событие в момент завершения смены представления.
    /// </summary>
    void ViewLeft();

    /// <summary>
    /// Вызывает событие в момент завершения загрузки представления.
    /// </summary>
    void ViewLoaded();

    /// <summary>
    /// Вызывает событие в момент начала загрузки представления.
    /// </summary>
    void ViewLoading();

    /// <summary>
    /// Вызывает событие в момент выгрузки представления.
    /// </summary>
    void ViewUnloaded();
}