using System;
using System.Threading;

namespace ProjectSpaceStation
{
    public delegate void AlertEventHandler(string message, double currentLevel);

    public sealed class StationMonitor
    {
        public event AlertEventHandler CriticalOxygenAlert;
        public event EventHandler OxygenRestoredAlert;

        private readonly LifeSupportSystem _lifeSupport;
        private readonly object _sync = new object();
        private readonly AutoResetEvent _stopSignal = new AutoResetEvent(false);
        private Thread _monitorThread;
        private volatile bool _isRunning;
        private bool _criticalAlertActive;

        public StationMonitor(LifeSupportSystem lifeSupport)
        {
            _lifeSupport = lifeSupport ?? throw new ArgumentNullException(nameof(lifeSupport));
        }

        public void Start()
        {
            lock (_sync)
            {
                if (_isRunning)
                    return;

                _stopSignal.Reset();
                _isRunning = true;
                _monitorThread = new Thread(RunMonitor)
                {
                    IsBackground = true,
                    Name = "StationMonitoringThread"
                };
                _monitorThread.Start();
            }

            Console.WriteLine("[SYSTEM] Background station monitoring thread started.");
        }

        public void Stop()
        {
            Thread threadToJoin;

            lock (_sync)
            {
                _isRunning = false;
                _stopSignal.Set();
                threadToJoin = _monitorThread;
                _monitorThread = null;
            }

            if (threadToJoin != null && threadToJoin != Thread.CurrentThread)
                threadToJoin.Join(TimeSpan.FromSeconds(4));

            Console.WriteLine("[SYSTEM] Background monitoring thread stopped.");
        }

        private void RunMonitor()
        {
            while (_isRunning && !_stopSignal.WaitOne(TimeSpan.FromSeconds(3)))
            {
                bool raiseCriticalAlert = false;
                double currentLevel;

                lock (_sync)
                {
                    _lifeSupport.DrainOxygen(1.5);
                    currentLevel = _lifeSupport.StationOxygenReserve;

                    if (currentLevel > 25.0)
                        _criticalAlertActive = false;
                    else if (currentLevel < 20.0 && !_criticalAlertActive)
                    {
                        _criticalAlertActive = true;
                        raiseCriticalAlert = true;
                    }
                }

                if (raiseCriticalAlert)
                    CriticalOxygenAlert?.Invoke(
                        "[ALERT] Critical oxygen reserve. Current level:",
                        currentLevel);
            }
        }

        public void ReplenishOxygen(double amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Oxygen replenishment must be positive.");

            bool raiseRestoredAlert = false;

            lock (_sync)
            {
                double previousLevel = _lifeSupport.StationOxygenReserve;
                _lifeSupport.AddOxygen(amount);
                double currentLevel = _lifeSupport.StationOxygenReserve;

                if (currentLevel > 25.0)
                    _criticalAlertActive = false;

                raiseRestoredAlert = previousLevel <= 50.0 && currentLevel > 50.0;
            }

            if (raiseRestoredAlert)
                OxygenRestoredAlert?.Invoke(this, EventArgs.Empty);
        }
    }
}