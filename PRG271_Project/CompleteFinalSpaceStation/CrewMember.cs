using System;

namespace ProjectSpaceStation
{
    public abstract class CrewMember : Entity
    {
        private string _rank = "Unassigned";

        public string Rank
        {
            get { return _rank; }
            protected set { _rank = string.IsNullOrWhiteSpace(value) ? "Unassigned" : value.Trim(); }
        }

        public bool IsOnDuty { get; protected set; }

        protected CrewMember(string id, string name, string rank) : base(id, name)
        {
            Rank = rank;
            IsOnDuty = true;
        }

        public override string GetStatus()
        {
            return Name + " (" + Rank + ") - " + (IsOnDuty ? "On Duty" : "Off Duty");
        }
    }
}