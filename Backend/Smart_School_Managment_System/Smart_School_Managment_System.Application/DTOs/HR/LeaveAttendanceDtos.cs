using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.HR
{
    // ==================== LEAVE DTOs ====================

    public class LeaveDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int NumberOfDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public long? ApprovedBy { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateLeaveRequestDto
    {
        public long EmployeeId { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }

    public class ApproveLeaveDto
    {
        public long LeaveId { get; set; }
        public long ApprovedBy { get; set; }
        public string ApprovalNotes { get; set; }
    }

    public class RejectLeaveDto
    {
        public long LeaveId { get; set; }
        public long RejectedBy { get; set; }
        public string RejectionReason { get; set; }
    }

    public class LeaveBalanceDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int AnnualLeaveTotal { get; set; }
        public int AnnualLeaveUsed { get; set; }
        public int AnnualLeaveRemaining { get; set; }
        public int SickLeaveUsed { get; set; }
        public int EmergencyLeaveUsed { get; set; }
        public int TotalLeavesThisYear { get; set; }
    }

    // ==================== ATTENDANCE DTOs ====================

    public class EmployeeAttendanceDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; }
        public bool IsLate { get; set; }
        public int LateMinutes { get; set; }
        public string Notes { get; set; }
    }

    public class TakeEmployeeAttendanceDto
    {
        public long EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class AttendanceReportDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
        public decimal AttendancePercentage { get; set; }
        public List<EmployeeAttendanceDto> Attendances { get; set; }
    }

    public class AttendanceSummaryDto
    {
        public DateTime Date { get; set; }
        public int TotalEmployees { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
        public int OnLeaveCount { get; set; }
        public decimal AttendanceRate { get; set; }
    }
}
