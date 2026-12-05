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
        public StationMonitor(LifeSupportSystem lifeSupport) { _lifeSupport = lifeSupport ?? throw new ArgumentNullException(nameof(lifeSupport)); }
        public void Start()
        {
            lock (_sync)
            {
                if (_monitorThread != null)
                { if (_monitorThread.IsAlive) return; _monitorThread = null; }
                _stopSignal.Reset(); _isRunning = true;
                _monitorThread = new Thread(RunMonitor) { IsBackground = true, Name = "StationMonitoringThread" };
                _monitorThread.Start();
            }
            Console.WriteLine("[SYSTEM] Background station monitoring thread started.");
        }
        public void Stop()
        {
            Thread thread;
            lock (_sync) { _isRunning = false; _stopSignal.Set(); thread = _monitorThread; }
            if (thread != null && thread != Thread.CurrentThread) thread.Join(TimeSpan.FromSeconds(4));
            lock (_sync) if (ReferenceEquals(_monitorThread, thread) && (_monitorThread == null || !_monitorThread.IsAlive)) _monitorThread = null;
            Console.WriteLine("[SYSTEM] Background monitoring thread stopped.");
        }
        private void RunMonitor()
        {
            while (_isRunning)
            {
                if (_stopSignal.WaitOne(TimeSpan.FromSeconds(3)) || !_isRunning) break;
                bool raise = false; double level;
                lock (_sync)
                {
                    _lifeSupport.DrainOxygen(1.5); level = _lifeSupport.StationOxygenReserve;
                    if (level > 25) _criticalAlertActive = false;
                    else if (level < 20 && !_criticalAlertActive) { _criticalAlertActive = true; raise = true; }
                }
                if (raise) RaiseCritical("[ALERT] Critical oxygen reserve. Current level:", level);
            }
        }
        public void ReplenishOxygen(double amount)
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Replenishment must be finite and positive.");
            bool restored;
            lock (_sync)
            {
                double before = _lifeSupport.StationOxygenReserve;
                _lifeSupport.AddOxygen(amount);
                double after = _lifeSupport.StationOxygenReserve;
                if (after > 25) _criticalAlertActive = false;
                restored = before <= 50 && after > 50;
            }
            if (restored) RaiseRestored();
        }
        private void RaiseCritical(string message, double level)
        {
            AlertEventHandler handlers = CriticalOxygenAlert; if (handlers == null) return;
            foreach (AlertEventHandler handler in handlers.GetInvocationList())
                try { handler(message, level); } catch (Exception ex) { Logger.Log("Critical alert subscriber failed: " + ex); }
        }
        private void RaiseRestored()
        {
            EventHandler handlers = OxygenRestoredAlert; if (handlers == null) return;
            foreach (EventHandler handler in handlers.GetInvocationList())
                try { handler(this, EventArgs.Empty); } catch (Exception ex) { Logger.Log("Oxygen-restored subscriber failed: " + ex); }
        }
    }
}