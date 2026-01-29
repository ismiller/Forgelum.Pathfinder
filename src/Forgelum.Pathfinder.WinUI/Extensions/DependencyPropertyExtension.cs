using Microsoft.UI.Xaml;

namespace Forgelum.Pathfinder.WinUI.Extensions;

public static class DependencyPropertyCreator
{
    public static DependencyProperty Register<TPropertyType, TOwnerType>(string propertyName, PropertyMetadata metadata) =>
        DependencyProperty.Register(propertyName, typeof(TPropertyType), typeof(TOwnerType), metadata);

    public static DependencyProperty Register<TPropertyType, TOwnerType>(string propertyName) =>
        DependencyProperty.Register(propertyName, typeof(TPropertyType), typeof(TOwnerType), new PropertyMetadata(default(TPropertyType)));

    public static DependencyProperty Register<TPropertyType, TOwnerType>(string propertyName, TPropertyType defaultValue) =>
        DependencyProperty.Register(propertyName, typeof(TPropertyType), typeof(TOwnerType), new PropertyMetadata(defaultValue));
    
    public static DependencyProperty Register<TPropertyType, TOwnerType>(string propertyName, PropertyChangedCallback propertyChangedCallback) =>
        DependencyProperty.Register(propertyName, typeof(TPropertyType), typeof(TOwnerType), new PropertyMetadata(default(TPropertyType), propertyChangedCallback));

    public static DependencyProperty Register<TPropertyType, TOwnerType>(string propertyName, TPropertyType defaultValue, PropertyChangedCallback propertyChangedCallback) =>
        DependencyProperty.Register(propertyName, typeof(TPropertyType), typeof(TOwnerType), new PropertyMetadata(defaultValue, propertyChangedCallback));
}
