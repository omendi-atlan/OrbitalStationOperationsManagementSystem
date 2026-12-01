using ProjectSpaceStation;

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void ExpectThrows<TException>(Action action, string message) where TException : Exception
{
    try { action(); }
    catch (TException) { return; }
    throw new InvalidOperationException(message);
}

var lifeSupport = new LifeSupportSystem("LS-TEST", 25, 15);
lifeSupport.DrainOxygen(5);
Assert(Math.Abs(lifeSupport.StationOxygenReserve - 20) < 0.001, "Oxygen drain failed.");
lifeSupport.AddOxygen(100);
Assert(Math.Abs(lifeSupport.StationOxygenReserve - 100) < 0.001, "Oxygen upper bound failed.");
ExpectThrows<ArgumentOutOfRangeException>(() => lifeSupport.DrainOxygen(-1), "Negative oxygen drain was accepted.");

var module = new StationModule("MOD-TEST", "Test Lab", 80, 10, false);
module.ShutDown("Test");
Assert(!module.IsOnline, "Module shutdown failed.");
module.PowerOn();
Assert(module.IsOnline, "Module restart failed.");

var astronaut = new Astronaut("A-TEST", "Test Astronaut", "Commander");
Assert(astronaut.StartEva("A-BUDDY"), "EVA did not start.");
Assert(astronaut.IsOnEva && astronaut.BuddyId == "A-BUDDY", "EVA state was not stored.");
ExpectThrows<SpaceStationException>(() => astronaut.StartEva("A-OTHER"), "Duplicate EVA was accepted.");
Assert(astronaut.EndEva() && !astronaut.IsOnEva, "EVA did not end safely.");

var monitoredLifeSupport = new LifeSupportSystem("LS-MONITOR", 20, 15);
var monitoredModule = new StationModule("MOD-MONITOR", "Non-essential Lab", 80, 20, false);
var consumers = new List<IPowerConsumer> { monitoredModule };
var monitor = new StationMonitor(monitoredLifeSupport);
var powerManager = new PowerManager(consumers, monitor);
using var criticalAlert = new ManualResetEventSlim(false);
int restoredAlerts = 0;
monitor.CriticalOxygenAlert += (message, level) => criticalAlert.Set();
monitor.OxygenRestoredAlert += (sender, args) => restoredAlerts++;
monitor.CriticalOxygenAlert += powerManager.OnCriticalOxygenAlert;

monitor.Start();
Assert(criticalAlert.Wait(TimeSpan.FromSeconds(5)), "Background monitor did not raise the low-oxygen alert.");
monitor.Stop();
Assert(!monitoredModule.IsOnline, "Power manager did not shed non-essential power.");
monitor.ReplenishOxygen(40);
Assert(restoredAlerts == 1, "Oxygen-restored event did not fire exactly once.");
Assert(monitoredModule.IsOnline, "Power manager did not restore non-essential power.");

var pod = new SupplyPod("POD-TEST", "Test Pod", 50, 30);
Assert(!pod.IsDocked, "New supply pod should be in transit.");
pod.MarkDocked();
Assert(pod.IsDocked, "Supply pod docking state was not updated.");

Console.WriteLine("PASS: life support, input guards, module power, EVA, background monitoring, power shedding, oxygen restoration and supply pod lifecycle.");
