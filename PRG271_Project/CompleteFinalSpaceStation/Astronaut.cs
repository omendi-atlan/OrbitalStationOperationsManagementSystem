using System;
namespace ProjectSpaceStation
{
    public class Astronaut : CrewMember
    {
        private static readonly object EvaSync = new object();
        private Astronaut _evaBuddy;
        public bool IsOnEva { get; private set; }
        public string BuddyId { get; private set; }
        public Astronaut(string id, string name, string rank) : base(id, name, rank) { BuddyId = null; }
        public bool StartEva(Astronaut buddy)
        {
            if (buddy == null) throw new ArgumentNullException(nameof(buddy));
            lock (EvaSync)
            {
                if (ReferenceEquals(this, buddy)) throw new SpaceStationException("An astronaut cannot be their own EVA buddy.");
                if (IsOnEva || buddy.IsOnEva) throw new SpaceStationException("Both astronauts must be available before EVA.");
                if (!IsOnDuty || !buddy.IsOnDuty) throw new SpaceStationException("Both EVA crew members must be on duty.");
                IsOnEva = true; IsOnDuty = false; BuddyId = buddy.Id; _evaBuddy = buddy;
                buddy.IsOnEva = true; buddy.IsOnDuty = false; buddy.BuddyId = Id; buddy._evaBuddy = this;
                return true;
            }
        }
        public bool EndEva()
        {
            lock (EvaSync)
            {
                if (!IsOnEva) { Console.WriteLine("  [EVA WARNING] " + Name + " is not currently on EVA."); return false; }
                Astronaut buddy = _evaBuddy;
                IsOnEva = false; IsOnDuty = true; BuddyId = null; _evaBuddy = null;
                if (buddy != null && ReferenceEquals(buddy._evaBuddy, this))
                { buddy.IsOnEva = false; buddy.IsOnDuty = true; buddy.BuddyId = null; buddy._evaBuddy = null; }
                return true;
            }
        }
        public override string GetStatus()
        {
            string status = base.GetStatus();
            return IsOnEva ? status + " | ON EVA (Buddy: " + BuddyId + ")" : status;
        }
    }
}