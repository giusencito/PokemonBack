using Application.Queries.Team;
using Application.Repositories;
using Common.Core.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using TypeDom = Domain.TypeAggregate.Type;


namespace Application.Queries.Types.Combo
{

    internal class TypeComboQueryHandler : IRequestHandler<TypeComboQuery, IEnumerable<ComboDTO>>
    {
        private readonly ITypeRepository typeRepository;

        public TypeComboQueryHandler(ITypeRepository typeRepository)
        {
            this.typeRepository = typeRepository;
        }

        public async Task<IEnumerable<ComboDTO>> Handle(TypeComboQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<TypeDom, bool>> fType = x => x.Deleted == null;
            Func<IQueryable<TypeDom>, IOrderedQueryable<TypeDom>> qOrder = query => (IOrderedQueryable<TypeDom>)query
           .OrderBy(x => x.Name);
            var list = await this.typeRepository.GetProjectedListAsync(predicate: fType,
                selector: x => new ComboDTO
                {
                    Key = x.Id,
                    Text = x.Name,
                }, qOrder
             );
            return list;
        }
    }
}
