using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.Transportation;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransportRoute = Smart_School_Managment_System.Core.Entities.Transportation.Route;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Transportation Controller - إدارة النقل المدرسي
    /// </summary>
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    public class TransportationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransportationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ═══════════════════════════════════════════════════════
        // Buses Management
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Get all buses
        /// </summary>
        [HttpGet("buses")]
        [ProducesResponseType(typeof(List<BusDto>), 200)]
        public async Task<IActionResult> GetAllBuses()
        {
            var buses = await _unitOfWork.Repository<Core.Entities.Transportation.Bus>().GetAllAsync();
            var busDtos = buses.Select(b => new BusDto
            {
                Id = b.Id,
                BusNumber = b.BusNumber,
                PlateNumber = b.PlateNumber,
                Model = b.Model,
                Year = b.Year,
                Capacity = b.Capacity,
                Condition = b.Condition.ToString(),
                Status = b.Status.ToString(),
                LastMaintenanceDate = b.LastMaintenanceDate,
                NextMaintenanceDate = b.NextMaintenanceDate,
                InsuranceExpiryDate = b.InsuranceExpiryDate,
                DriverName = b.DriverName,
                DriverContact = b.DriverContact
            }).ToList();

            return Ok(new { success = true, data = busDtos });
        }

        /// <summary>
        /// Get bus by ID
        /// </summary>
        [HttpGet("buses/{id}")]
        [ProducesResponseType(typeof(BusDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBusById(long id)
        {
            var bus = await _unitOfWork.Repository<Core.Entities.Transportation.Bus>().GetByIdAsync((int)id);
            if (bus == null)
                return NotFound(new { success = false, message = "الباص غير موجود" });

            var busDto = new BusDto
            {
                Id = bus.Id,
                BusNumber = bus.BusNumber,
                PlateNumber = bus.PlateNumber,
                Model = bus.Model,
                Year = bus.Year,
                Capacity = bus.Capacity,
                Condition = bus.Condition.ToString(),
                Status = bus.Status.ToString(),
                DriverName = bus.DriverName,
                DriverContact = bus.DriverContact
            };

            return Ok(new { success = true, data = busDto });
        }

        /// <summary>
        /// Add new bus
        /// </summary>
        [HttpPost("buses")]
        [ProducesResponseType(typeof(BusDto), 201)]
        public async Task<IActionResult> AddBus([FromBody] CreateBusRequest request)
        {
            var bus = new Core.Entities.Transportation.Bus
            {
                BusNumber = request.BusNumber,
                PlateNumber = request.PlateNumber,
                Model = request.Model,
                Year = request.Year,
                Capacity = request.Capacity,
                Condition = Core.Enums.BusCondition.Good,
                Status = Core.Enums.BusStatus.Active,
                DriverName = request.DriverName,
                DriverContact = request.DriverContact,
                SupervisorName = request.SupervisorName
            };

            await _unitOfWork.Repository<Core.Entities.Transportation.Bus>().AddAsync(bus);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBusById), new { id = bus.Id },
                new { success = true, message = "تم إضافة الباص بنجاح", data = bus });
        }

        /// <summary>
        /// Update bus
        /// </summary>
        [HttpPut("buses/{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateBus(long id, [FromBody] UpdateBusRequest request)
        {
            var bus = await _unitOfWork.Repository<Core.Entities.Transportation.Bus>().GetByIdAsync((int)id);
            if (bus == null)
                return NotFound(new { success = false, message = "الباص غير موجود" });

            bus.BusNumber = request.BusNumber;
            bus.PlateNumber = request.PlateNumber;
            bus.Model = request.Model;
            bus.Year = request.Year;
            bus.Capacity = request.Capacity;
            bus.DriverName = request.DriverName;
            bus.DriverContact = request.DriverContact;
            bus.SupervisorName = request.SupervisorName;

            _unitOfWork.Repository<Core.Entities.Transportation.Bus>().Update(bus);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "تم تحديث بيانات الباص بنجاح" });
        }

        // ═══════════════════════════════════════════════════════
        // Routes Management
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Get all routes
        /// </summary>
        [HttpGet("routes")]
        [ProducesResponseType(typeof(List<RouteDto>), 200)]
        public async Task<IActionResult> GetAllRoutes()
        {
            var routes = await _unitOfWork.Repository<TransportRoute>().GetAllAsync();
            var routeDtos = routes.Select(r => new RouteDto
            {
                Id = r.Id,
                RouteName = r.RouteName,
                StartLocation = r.StartLocation,
                EndLocation = r.EndLocation
            }).ToList();

            return Ok(new { success = true, data = routeDtos });
        }

        /// <summary>
        /// Add new route
        /// </summary>
        [HttpPost("routes")]
        [ProducesResponseType(typeof(RouteDto), 201)]
        public async Task<IActionResult> AddRoute([FromBody] CreateRouteRequest request)
        {
            var route = new TransportRoute
            {
                RouteName = request.RouteName,
                StartLocation = request.StartLocation,
                EndLocation = request.EndLocation
            };

            await _unitOfWork.Repository<TransportRoute>().AddAsync(route);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAllRoutes), new { id = route.Id },
                new { success = true, message = "تم إضافة المسار بنجاح", data = route });
        }

        // ═══════════════════════════════════════════════════════
        // Subscriptions Management
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Get all subscriptions
        /// </summary>
        [HttpGet("subscriptions")]
        [ProducesResponseType(typeof(List<TransportSubscriptionDto>), 200)]
        public async Task<IActionResult> GetAllSubscriptions()
        {
            var subscriptions = await _unitOfWork.Repository<Core.Entities.Transportation.TransportSubscription>().GetAllAsync();
            return Ok(new { success = true, data = subscriptions });
        }

        /// <summary>
        /// Get student subscription
        /// </summary>
        [HttpGet("subscriptions/student/{studentId}")]
        [ProducesResponseType(typeof(TransportSubscriptionDto), 200)]
        public async Task<IActionResult> GetStudentSubscription(long studentId)
        {
            var subscriptions = await _unitOfWork.Repository<Core.Entities.Transportation.TransportSubscription>().GetAllAsync();
            var subscription = subscriptions.FirstOrDefault(s => s.StudentId == studentId);

            if (subscription == null)
                return NotFound(new { success = false, message = "لا يوجد اشتراك للطالب" });

            return Ok(new { success = true, data = subscription });
        }

        /// <summary>
        /// Subscribe student to transportation
        /// </summary>
        [HttpPost("subscriptions")]
        [ProducesResponseType(typeof(TransportSubscriptionDto), 201)]
        public async Task<IActionResult> SubscribeStudent([FromBody] CreateSubscriptionRequest request)
        {
            var subscription = new Core.Entities.Transportation.TransportSubscription
            {
                StudentId = request.StudentId,
                RouteId = request.RouteId,
                BusId = request.BusId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PickupLocation = request.PickupLocation,
                DropOffLocation = request.DropOffLocation
            };

            await _unitOfWork.Repository<Core.Entities.Transportation.TransportSubscription>().AddAsync(subscription);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentSubscription), new { studentId = subscription.StudentId },
                new { success = true, message = "تم اشتراك الطالب في النقل بنجاح", data = subscription });
        }
    }

    #region Request DTOs

    public class CreateBusRequest
    {
        public required string BusNumber { get; set; }
        public required string PlateNumber { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public int Capacity { get; set; }
        public required string DriverName { get; set; }
        public string? DriverContact { get; set; }
        public string? SupervisorName { get; set; }
    }

    public class UpdateBusRequest
    {
        public required string BusNumber { get; set; }
        public required string PlateNumber { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public int Capacity { get; set; }
        public required string DriverName { get; set; }
        public string? DriverContact { get; set; }
        public string? SupervisorName { get; set; }
    }

    public class CreateRouteRequest
    {
        public required string RouteName { get; set; }
        public required string StartLocation { get; set; }
        public required string EndLocation { get; set; }
    }

    public class CreateSubscriptionRequest
    {
        public long StudentId { get; set; }
        public long RouteId { get; set; }
        public long BusId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public required string PickupLocation { get; set; }
        public required string DropOffLocation { get; set; }
    }

    #endregion
}
