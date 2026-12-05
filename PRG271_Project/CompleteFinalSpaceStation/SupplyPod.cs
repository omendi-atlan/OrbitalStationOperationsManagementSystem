using System;

namespace ProjectSpaceStation
{
    public class SupplyPod : Entity
    {
        private readonly object _sync = new object();

        public double OxygenCargo { get; private set; }
        public int EstimatedDockSeconds { get; private set; }
        public bool IsDocked { get; private set; }

        public SupplyPod(string id, string name, double oxygenCargo, int estimatedDockSeconds)
            : base(id, name)
        {
            if (double.IsNaN(oxygenCargo) || double.IsInfinity(oxygenCargo) || oxygenCargo <= 0)
                throw new ArgumentOutOfRangeException(nameof(oxygenCargo), "Oxygen cargo must be a finite positive value.");
            if (estimatedDockSeconds < 1)
                throw new ArgumentOutOfRangeException(nameof(estimatedDockSeconds), "Docking estimate must be at least one second.");

            OxygenCargo = oxygenCargo;
            EstimatedDockSeconds = estimatedDockSeconds;
            IsDocked = false;
        }

        public void DockTo(StationMonitor monitor)
        {
            if (monitor == null)
                throw new ArgumentNullException(nameof(monitor));

            lock (_sync)
            {
                if (IsDocked)
                    throw new InvalidOperationException("This supply pod has already been docked.");

                // Replenish first. If that operation fails, the pod remains available to retry.
                monitor.ReplenishOxygen(OxygenCargo);
                IsDocked = true;
            }
        }

        public override string GetStatus()
        {
            return string.Format(
                "Pod {0} [{1}] | O2 cargo: {2:F1}% | ETA: {3}s | {4}",
                Name, Id, OxygenCargo, EstimatedDockSeconds, IsDocked ? "DOCKED" : "IN TRANSIT");
        }
    }
}