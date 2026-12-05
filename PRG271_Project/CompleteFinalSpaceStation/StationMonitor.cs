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
                if (_monitorThread != null)
                {
                    if (_monitorThread.IsAlive)
                        return;
                    _monitorThread = null;
                }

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
            }

            if (threadToJoin != null && threadToJoin != Thread.CurrentThread)
                threadToJoin.Join(TimeSpan.FromSeconds(4));

            lock (_sync)
            {
                if (ReferenceEquals(_monitorThread, threadToJoin) &&
                    (_monitorThread == null || !_monitorThread.IsAlive))
                    _monitorThread = null;
            }

            Console.WriteLine("[SYSTEM] Background monitoring thread stopped.");
        }

        private void RunMonitor()
        {
            while (_isRunning)
            {
                if (_stopSignal.WaitOne(TimeSpan.FromSeconds(3)) || !_isRunning)
                    break;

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
                    RaiseCriticalOxygenAlert(
                        "[ALERT] Critical oxygen reserve. Current level:",
                        currentLevel);
            }
        }

        public void ReplenishOxygen(double amount)
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Oxygen replenishment must be finite and positive.");

            bool raiseRestoredAlert;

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
                RaiseOxygenRestoredAlert();
        }

        private void RaiseCriticalOxygenAlert(string message, double currentLevel)
        {
            AlertEventHandler handlers = CriticalOxygenAlert;
            if (handlers == null)
                return;

            foreach (AlertEventHandler handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(message, currentLevel);
                }
                catch (Exception ex)
                {
                    Logger.Log("Critical oxygen alert subscriber failed: " + ex);
                }
            }
        }

        private void RaiseOxygenRestoredAlert()
        {
            EventHandler handlers = OxygenRestoredAlert;
            if (handlers == null)
                return;

            foreach (EventHandler handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    Logger.Log("Oxygen-restored alert subscriber failed: " + ex);
                }
            }
        }
    }
}