using System.Collections.ObjectModel;

namespace MiniSmartHomeLib;

public class DeviceGroup
{
    private readonly List<SmartDevice> _devices = new();

    public IReadOnlyList<SmartDevice> Devices =>
        new ReadOnlyCollection<SmartDevice>(_devices);

    public void AddDevice(SmartDevice device)
    {
        if (device is null)
            throw new ArgumentNullException(nameof(device));

        if (_devices.Any(d => d.DeviceId == device.DeviceId))
            throw new InvalidOperationException("Duplicate device id.");

        _devices.Add(device);
    }

    public void TurnOffAll()
    {
        foreach (var device in _devices)
            device.TurnOff();
    }

    public void PrintStatuses()
    {
        foreach (var device in _devices)
            Console.WriteLine(device.GetStatus());
    }
}

