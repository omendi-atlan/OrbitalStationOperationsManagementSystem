using System;

namespace ProjectSpaceStation
{
    public abstract class Entity : IEntity
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        protected Entity(string id, string name)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Entity ID is required.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Entity name is required.", nameof(name));

            Id = id.Trim();
            Name = name.Trim();
        }

        public abstract string GetStatus();
    }
}