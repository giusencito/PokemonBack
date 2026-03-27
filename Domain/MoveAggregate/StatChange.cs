using Common.Core.Base;
using Domain.MoveAggregate.@enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MoveAggregate
{
    public class StatChange : EntityBase
    {
        public Guid Id { get;  private set; }
        public int Amount { get; private set; }
        public Stat Stat { get; private set; }
        public Guid MoveId { get; private set; }
        public Move Move { get; private set; }

        public static StatChange Create( int amount, Stat stat, Guid MoveId)
        {
            var statChange = new StatChange()
            {
                Amount = amount,
                Stat = stat,
                MoveId = MoveId
            };
            return statChange;
        }

    }
}
