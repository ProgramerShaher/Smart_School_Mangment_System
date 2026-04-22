using System;

namespace Smart_School_Managment_System.Application.DTOs.Transportation
{
    public class BusDto
    {
        public long Id { get; set; }
        public string BusNumber { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public int? Year { get; set; }
        public int Capacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public int AvailableSeats { get; set; }
        public string Condition { get; set; }
        public string Status { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
        public string DriverName { get; set; }
        public string DriverContact { get; set; }
    }

    public class RouteDto
    {
        public long Id { get; set; }
        public string RouteName { get; set; }
        public string StartLocation { get; set; }
        public string EndLocation { get; set; }
        public decimal Distance { get; set; }
        public int EstimatedDuration { get; set; }
        public bool IsActive { get; set; }
    }

    public class TransportSubscriptionDto
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public long RouteId { get; set; }
        public string RouteName { get; set; }
        public long BusId { get; set; }
        public string BusNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PickupLocation { get; set; }
        public string DropOffLocation { get; set; }
        public string Status { get; set; }
        public decimal MonthlyFee { get; set; }
        public string PaymentStatus { get; set; }
    }

    public class TransportStatisticsDto
    {
        public int TotalBuses { get; set; }
        public int ActiveBuses { get; set; }
        public int BusesUnderMaintenance { get; set; }
        public int TotalRoutes { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int TotalStudentsTransported { get; set; }
        public decimal TotalCapacity { get; set; }
        public decimal CurrentOccupancyRate { get; set; }
    }
}
