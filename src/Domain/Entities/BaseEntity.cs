using System;

namespace Domain.Entities
{
    public abstract class BaseEntity<T>
    {
        public T Id { get; protected set; }
        public DateTimeOffset CreatedAt { get; protected set; }
        public DateTimeOffset UpdatedAt { get; protected set; }
        public bool Deleted { get; protected set; }
    }
}
