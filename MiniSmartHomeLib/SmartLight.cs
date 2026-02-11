namespace MiniSmartHomeLib;

public class SmartLight : SmartDevice
{
    private int _brightness;

    public SmartLight(string deviceId, string name)
        : base(deviceId, name)
    {
        _brightness = 0;
    }

    public void SetBrightness(int value)
    {
        if (value < 0 || value > 100)
            throw new ArgumentException("Brightness must be between 0 and 100.");

        if (!Power.IsPoweredOn)
            throw new InvalidOperationException("Light must be powered on to change brightness.");

        _brightness = value;
    }

    public override string GetStatus()
    {
        return $"Light '{Name}' | Online: {Power.IsOnline} | Power: {Power.IsPoweredOn} | Brightness: {_brightness}";
    }
}
