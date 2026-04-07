namespace ShowCase.MauiBlazor.Services;

/// <summary>
/// Servizio che astrae le informazioni native del dispositivo.
/// Utile per iniettarlo nei componenti Razor condivisi con la SharedLib.
/// </summary>
public interface INativeDeviceService
{
    string Platform { get; }
    string Version { get; }
    string Model { get; }
    bool IsPhysicalDevice { get; }
}
