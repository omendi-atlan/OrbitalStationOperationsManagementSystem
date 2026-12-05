using System;
namespace ProjectSpaceStation
{
    public class LifeSupportSystem : Entity
    {
        private double _stationOxygenReserve;
        private double _powerDrawKw;
        public double StationOxygenReserve { get { return _stationOxygenReserve; } private set { EnsureFinite(value, nameof(value)); _stationOxygenReserve = Math.Max(0, Math.Min(100, value)); } }
        public double PowerDrawKw
        {
            get { return _powerDrawKw; }
            set { EnsureFinite(value, nameof(value)); if (value < 0) throw new ArgumentOutOfRangeException(nameof(value)); _powerDrawKw = value; }
        }
        public bool IsOnline { get; private set; }
        public LifeSupportSystem(string id, double initialOxygen, double powerDrawKw) : base(id, "Life Support Core")
        {
            EnsureFinite(initialOxygen, nameof(initialOxygen));
            if (initialOxygen < 0 || initialOxygen > 100) throw new ArgumentOutOfRangeException(nameof(initialOxygen));
            StationOxygenReserve = initialOxygen; PowerDrawKw = powerDrawKw; IsOnline = true;
        }
        public void DrainOxygen(double amount)
        {
            EnsureFinite(amount, nameof(amount)); if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            StationOxygenReserve = Math.Max(0, StationOxygenReserve - amount);
        }
        public void AddOxygen(double amount)
        {
            EnsureFinite(amount, nameof(amount)); if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            StationOxygenReserve = Math.Min(100, StationOxygenReserve + amount);
        }
        private static void EnsureFinite(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException(name, "Value must be finite.");
        }
        public override string GetStatus()
        {
            return string.Format("Life Support | Station O2 Reserve: {0:F1}% | Power: {1:F1} kW | {2}", StationOxygenReserve, PowerDrawKw, IsOnline ? "ONLINE" : "OFFLINE");
        }
    }
}