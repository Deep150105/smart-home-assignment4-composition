namespace MiniSmartHomeLib;

public abstract class SmartDevice
{
    public string DeviceId { get; }
    public string Name { get; private set; }
    public PowerModule Power { get; }

    protected SmartDevice(string deviceId, string name)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
            throw new ArgumentException("DeviceId cannot be blank.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be blank.");

        DeviceId = deviceId;
        Name = name.Trim();
        Power = new PowerModule();
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name cannot be blank.");

        Name = newName.Trim();
    }

    public virtual void SetOnline(bool online)
    {
        Power.SetOnline(online);
    }

    public virtual void TurnOn()
    {
        Power.TurnOn();
    }

    public virtual void TurnOff()
    {
        Power.TurnOff();
    }

    public abstract string GetStatus();
}
