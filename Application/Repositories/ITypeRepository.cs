using Common.Core.Base;
using Domain.TypeAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Type = Domain.TypeAggregate.Type;

namespace Application.Repositories
{
    public interface ITypeRepository : IRepositoryBase<Type>
    {
    }
}
