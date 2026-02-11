using MiniSmartHomeLib;

var group = new DeviceGroup();

var light = new SmartLight("L1", "Living Room Light");

// Intentional error: try to turn on while offline
try
{
    light.TurnOn();
}
catch (Exception ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}

light.Rename("Main Light");
light.SetOnline(true);
light.TurnOn();
light.SetBrightness(75);

group.AddDevice(light);

Console.WriteLine("\nStatus after setup:");
group.PrintStatuses();

Console.WriteLine("\nTurning off all devices...");
group.TurnOffAll();

Console.WriteLine("\nFinal status:");
group.PrintStatuses();
