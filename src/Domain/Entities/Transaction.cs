using Domain.Enum;
using System;

namespace Domain.Entities
{
    public class Transaction : BaseEntity<Guid>
    {
        public int Value { get; private set; }
        public ETransactionType Type { get; private set; }
        public string Description { get; private set; }
    }
}
