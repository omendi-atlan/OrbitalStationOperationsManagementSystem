using System;
using System.Collections.Generic;

namespace ProjectSpaceStation
{
    public sealed class PowerManager
    {
        private readonly IPowerConsumer[] _consumers;
        private readonly object _sync = new object();

        public PowerManager(IList<IPowerConsumer> consumers, StationMonitor monitor)
        {
            if (consumers == null)
                throw new ArgumentNullException(nameof(consumers));
            if (monitor == null)
                throw new ArgumentNullException(nameof(monitor));

            List<IPowerConsumer> snapshot = new List<IPowerConsumer>(consumers.Count);
            foreach (IPowerConsumer consumer in consumers)
            {
                if (consumer == null)
                    throw new ArgumentException("Power consumer collections cannot contain null entries.", nameof(consumers));
                snapshot.Add(consumer);
            }

            _consumers = snapshot.ToArray();
            monitor.OxygenRestoredAlert += HandleOxygenRestored;
        }

        public void OnCriticalOxygenAlert(string message, double currentLevel)
        {
            string levelText = currentLevel <= 0
                ? "Oxygen reserve exhausted."
                : (message ?? "Critical oxygen reserve.") + " " + currentLevel.ToString("F1") + "%";

            Console.WriteLine("\n[POWER MANAGER] " + levelText + " Initiating emergency power-shedding.");
            Logger.Log("Power-shedding initiated at oxygen level " + currentLevel.ToString("F1") + "%.");

            lock (_sync)
            {
                foreach (IPowerConsumer consumer in _consumers)
                {
                    if (!consumer.IsEssential && consumer.IsOnline)
                        TryConsumerAction(consumer, false);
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
                        TryConsumerAction(consumer, true);
                }
            }
        }

        private static void TryConsumerAction(IPowerConsumer consumer, bool powerOn)
        {
            try
            {
                if (powerOn)
                    consumer.PowerOn();
                else
                    consumer.ShutDown("Emergency oxygen preservation");
            }
            catch (Exception ex)
            {
                Logger.Log("Power consumer operation failed for " + consumer.GetType().FullName + ": " + ex);
            }
        }
    }
}