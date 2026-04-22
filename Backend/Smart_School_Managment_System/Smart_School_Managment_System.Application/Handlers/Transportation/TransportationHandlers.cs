using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Transportation;
using Smart_School_Managment_System.Application.DTOs.Transportation;
using Smart_School_Managment_System.Application.Queries.Transportation;
using Smart_School_Managment_System.Core.Entities.Transportation;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Transportation
{
    /// <summary>
    /// معالجات الأوامر والاستعلامات الخاصة بوحدة النقل
    /// </summary>
    public class TransportationHandlers :
        // Bus Handlers
        IRequestHandler<CreateBusCommand, BusDto>,
        IRequestHandler<UpdateBusCommand, BusDto>,
        IRequestHandler<DeleteBusCommand, bool>,
        IRequestHandler<GetAllBusesQuery, List<BusDto>>,
        IRequestHandler<GetBusByIdQuery, BusDto>,
        // Route Handlers
        IRequestHandler<CreateRouteCommand, RouteDto>,
        IRequestHandler<GetAllRoutesQuery, List<RouteDto>>,
        // Subscription Handlers
        IRequestHandler<AssignStudentToTransportCommand, TransportSubscriptionDto>,
        IRequestHandler<RemoveStudentFromTransportCommand, bool>,
        IRequestHandler<GetStudentTransportQuery, TransportSubscriptionDto>,
        IRequestHandler<GetBusPassengersQuery, List<TransportSubscriptionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TransportationHandlers(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // ==================== BUS HANDLERS ====================

        /// <summary>
        /// معالجة إنشاء حافلة جديدة
        /// </summary>
        public async Task<BusDto> Handle(CreateBusCommand request, CancellationToken cancellationToken)
        {
            var bus = _mapper.Map<Bus>(request);
            await _unitOfWork.Repository<Bus>().AddAsync(bus);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<BusDto>(bus);
        }

        /// <summary>
        /// معالجة تحديث بيانات الحافلة
        /// </summary>
        public async Task<BusDto> Handle(UpdateBusCommand request, CancellationToken cancellationToken)
        {
            var bus = await _unitOfWork.Repository<Bus>().GetByIdAsync(request.Id);
            if (bus == null) throw new System.Exception("الحافلة غير موجودة");

            if(!string.IsNullOrEmpty(request.DriverName)) bus.DriverName = request.DriverName;
            if(!string.IsNullOrEmpty(request.DriverContact)) bus.DriverContact = request.DriverContact;
            if(!string.IsNullOrEmpty(request.SupervisorName)) bus.SupervisorName = request.SupervisorName;

            _unitOfWork.Repository<Bus>().Update(bus);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<BusDto>(bus);
        }

        /// <summary>
        /// معالجة حذف الحافلة
        /// </summary>
        public async Task<bool> Handle(DeleteBusCommand request, CancellationToken cancellationToken)
        {
            var bus = await _unitOfWork.Repository<Bus>().GetByIdAsync(request.Id);
            if (bus == null) return false;

            _unitOfWork.Repository<Bus>().Delete(bus);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// معالجة جلب جميع الحافلات مع حساب عدد المشتركين
        /// </summary>
        public async Task<List<BusDto>> Handle(GetAllBusesQuery request, CancellationToken cancellationToken)
        {
            var buses = await _unitOfWork.Repository<Bus>().GetAllAsync();
            var busDtos = _mapper.Map<List<BusDto>>(buses);
            
            var allSubs = await _unitOfWork.Repository<TransportSubscription>().GetAllAsync();
           

            if (!string.IsNullOrEmpty(request.Status))
            {
                busDtos = busDtos.Where(b => b.Status == request.Status).ToList();
            }

            return busDtos;
        }

        /// <summary>
        /// معالجة جلب تفاصيل حافلة
        /// </summary>
        public async Task<BusDto> Handle(GetBusByIdQuery request, CancellationToken cancellationToken)
        {
            var bus = await _unitOfWork.Repository<Bus>().GetByIdAsync(request.Id);
            if (bus == null) return null;
            return _mapper.Map<BusDto>(bus);
        }

        // ==================== ROUTE HANDLERS ====================

        /// <summary>
        /// معالجة إنشاء مسار جديد
        /// </summary>
        public async Task<RouteDto> Handle(CreateRouteCommand request, CancellationToken cancellationToken)
        {
            var route = _mapper.Map<Route>(request);
            await _unitOfWork.Repository<Route>().AddAsync(route);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<RouteDto>(route);
        }

        /// <summary>
        /// معالجة جلب جميع المسارات
        /// </summary>
        public async Task<List<RouteDto>> Handle(GetAllRoutesQuery request, CancellationToken cancellationToken)
        {
            var routes = await _unitOfWork.Repository<Route>().GetAllAsync();
            return _mapper.Map<List<RouteDto>>(routes);
        }

        // ==================== SUBSCRIPTION HANDLERS ====================

        /// <summary>
        /// معالجة تسجيل طالب في النقل مع التحقق من السعة
        /// </summary>
        public async Task<TransportSubscriptionDto> Handle(AssignStudentToTransportCommand request, CancellationToken cancellationToken)
        {
            // 1. Check Capacity
            var allSubs = await _unitOfWork.Repository<TransportSubscription>().GetAllAsync();
            var currentBusLoad = allSubs.Count(s => s.BusId == request.BusId && s.IsActive);
            
            var bus = await _unitOfWork.Repository<Bus>().GetByIdAsync(request.BusId);
            if (bus == null) throw new System.Exception("الحافلة غير موجودة");

            if (currentBusLoad >= bus.Capacity)
            {
                throw new System.Exception($"عفواً، الحافلة رقم {bus.BusNumber} ممتلئة بالكامل (السعة: {bus.Capacity})");
            }

            // 2. Create Subscription
            var sub = _mapper.Map<TransportSubscription>(request);
            sub.IsActive = true;
            
            await _unitOfWork.Repository<TransportSubscription>().AddAsync(sub);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TransportSubscriptionDto>(sub);
        }

        /// <summary>
        /// معالجة إلغاء اشتراك
        /// </summary>
        public async Task<bool> Handle(RemoveStudentFromTransportCommand request, CancellationToken cancellationToken)
        {
            var sub = await _unitOfWork.Repository<TransportSubscription>().GetByIdAsync(request.SubscriptionId);
            if (sub == null) return false;

            sub.IsActive = false;
            sub.EndDate = System.DateTime.UtcNow;
            
            _unitOfWork.Repository<TransportSubscription>().Update(sub);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// معالجة جلب اشتراك طالب
        /// </summary>
        public async Task<TransportSubscriptionDto> Handle(GetStudentTransportQuery request, CancellationToken cancellationToken)
        {
            var allSubs = await _unitOfWork.Repository<TransportSubscription>().GetAllAsync();
            var activeSub = allSubs.FirstOrDefault(s => s.StudentId == request.StudentId && s.IsActive);
            
            if (activeSub == null) return null;

            var bus = await _unitOfWork.Repository<Bus>().GetByIdAsync(activeSub.BusId);
            var route = await _unitOfWork.Repository<Route>().GetByIdAsync(activeSub.RouteId);
            
            activeSub.Bus = bus;
            activeSub.Route = route;

            return _mapper.Map<TransportSubscriptionDto>(activeSub);
        }

        /// <summary>
        /// معالجة جلب ركاب حافلة معينة
        /// </summary>
        public async Task<List<TransportSubscriptionDto>> Handle(GetBusPassengersQuery request, CancellationToken cancellationToken)
        {
             var allSubs = await _unitOfWork.Repository<TransportSubscription>().GetAllAsync();
             var passengers = allSubs.Where(s => s.BusId == request.BusId && s.IsActive).ToList();
             
             var dtos = new List<TransportSubscriptionDto>();
             foreach(var p in passengers)
             {
                 var dto = _mapper.Map<TransportSubscriptionDto>(p);
                 var student = await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Students.Student>().GetByIdAsync(p.StudentId);
                 if(student != null) dto.StudentName = student.FullName;
                 dtos.Add(dto);
             }
             
             return dtos;
        }
    }
}
