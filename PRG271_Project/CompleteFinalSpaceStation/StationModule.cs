using System;

namespace ProjectSpaceStation
{
    public class StationModule : Entity, IPowerConsumer
    {
        private double _oxygenPercent;
        private double _powerDrawKw;

        public double OxygenPercent
        {
            get { return _oxygenPercent; }
            set
            {
                EnsureFinite(value, nameof(value));
                _oxygenPercent = Math.Max(0.0, Math.Min(100.0, value));
            }
        }

        public double PowerDrawKw
        {
            get { return _powerDrawKw; }
            private set
            {
                EnsureFinite(value, nameof(value));
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Power draw must be non-negative.");
                _powerDrawKw = value;
            }
        }

        public bool IsEssential { get; private set; }
        public bool IsOnline { get; private set; }

        public StationModule(string id, string name, double oxygenPercent, double powerDrawKw, bool isEssential)
            : base(id, name)
        {
            OxygenPercent = oxygenPercent;
            PowerDrawKw = powerDrawKw;
            IsEssential = isEssential;
            IsOnline = true;
        }

        public void ShutDown(string reason)
        {
            if (!IsOnline)
                return;

            IsOnline = false;
            Console.WriteLine("  [POWER] Module '" + Name + "' shut down: " + (reason ?? "No reason supplied."));
        }

        public void PowerOn()
        {
            if (IsOnline)
                return;

            IsOnline = true;
            Console.WriteLine("  [POWER] Module '" + Name + "' powered back online.");
        }

        public void DrainOxygen(double amount)
        {
            EnsureFinite(amount, nameof(amount));
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Oxygen drain cannot be negative.");
            if (IsOnline)
                OxygenPercent = Math.Max(0, OxygenPercent - amount);
        }

        private static void EnsureFinite(double value, string parameterName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentOutOfRangeException(parameterName, "Value must be finite.");
        }

        public override string GetStatus()
        {
            string power = IsOnline ? "Online (" + PowerDrawKw.ToString("F1") + " kW)" : "OFFLINE";
            string essential = IsEssential ? "ESSENTIAL" : "non-essential";
            return Name + " [" + Id + "] | O2: " + OxygenPercent.ToString("F1") +
                   "% | " + power + " | " + essential;
        }
    }
}