namespace ShowCase.MauiBlazor.Services;

public class NativeDeviceService : INativeDeviceService
{
    public string Platform => DeviceInfo.Current.Platform.ToString();
    public string Version  => DeviceInfo.Current.VersionString;
    public string Model    => DeviceInfo.Current.Model;
    public bool IsPhysicalDevice => DeviceInfo.Current.DeviceType == DeviceType.Physical;
}
