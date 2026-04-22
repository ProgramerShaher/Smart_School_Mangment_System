using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Queries.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج استعلام جلب جميع أولياء الأمور
    /// </summary>
    public class GetAllParentsQueryHandler : IRequestHandler<GetAllParentsQuery, List<ParentDto>>
    {
        private readonly IRepository<Parent> _parentRepository;
        private readonly IMapper _mapper;

        public GetAllParentsQueryHandler(IRepository<Parent> parentRepository, IMapper mapper)
        {
            _parentRepository = parentRepository;
            _mapper = mapper;
        }

        public async Task<List<ParentDto>> Handle(GetAllParentsQuery request, CancellationToken cancellationToken)
        {
            var parents = await _parentRepository.GetAllAsync();
            
            var pagedParents = parents
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return _mapper.Map<List<ParentDto>>(pagedParents);
        }
    }
}
