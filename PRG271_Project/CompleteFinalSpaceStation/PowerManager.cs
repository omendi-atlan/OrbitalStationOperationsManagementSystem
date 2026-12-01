using System;
using System.Collections.Generic;

namespace ProjectSpaceStation
{
    public sealed class PowerManager
    {
        private readonly IList<IPowerConsumer> _consumers;
        private readonly object _sync = new object();

        public PowerManager(IList<IPowerConsumer> consumers, StationMonitor monitor)
        {
            _consumers = consumers ?? throw new ArgumentNullException(nameof(consumers));
            if (monitor == null)
                throw new ArgumentNullException(nameof(monitor));

            monitor.OxygenRestoredAlert += HandleOxygenRestored;
        }

        public void OnCriticalOxygenAlert(string message, double currentLevel)
        {
            string levelText = currentLevel <= 0
                ? "Oxygen reserve exhausted."
                : message + " " + currentLevel.ToString("F1") + "%.";

            Console.WriteLine("\n[POWER MANAGER] " + levelText + " Initiating emergency power-shedding.");
            Logger.Log("Power-shedding initiated at oxygen level " + currentLevel.ToString("F1") + "%.");

            lock (_sync)
            {
                foreach (IPowerConsumer consumer in _consumers)
                {
                    if (!consumer.IsEssential && consumer.IsOnline)
                        consumer.ShutDown("Emergency oxygen preservation");
                }
            }
        }

        private void HandleOxygenRestored(object sender, EventArgs e)
        {
            Console.WriteLine("\n[POWER MANAGER] Oxygen reserve restored. Restarting non-essential systems.");
            Logger.Log("Oxygen restored; restarting non-essential systems.");

            lock (_sync)
            {
                foreach (IPowerConsumer consumer in _consumers)
                {
                    if (!consumer.IsEssential && !consumer.IsOnline)
                        consumer.PowerOn();
                }
            }
        }
    }
}