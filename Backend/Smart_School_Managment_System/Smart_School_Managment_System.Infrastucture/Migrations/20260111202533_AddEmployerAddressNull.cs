using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smart_School_Managment_System.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployerAddressNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buses_EntityBase_Id",
                table: "Buses");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_SentBy",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Routes_EntityBase_Id",
                table: "Routes");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscriptions_Buses_BusId",
                table: "TransportSubscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscriptions_EntityBase_Id",
                table: "TransportSubscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscriptions_Routes_RouteId",
                table: "TransportSubscriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscriptions_Students_StudentId",
                table: "TransportSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Username",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_StudentFees_DueDate",
                table: "StudentFees");

            migrationBuilder.DropIndex(
                name: "IX_StudentFees_StudentId_AcademicYearId",
                table: "StudentFees");

            migrationBuilder.DropIndex(
                name: "IX_StudentFees_StudentId_IsPaid",
                table: "StudentFees");

            migrationBuilder.DropIndex(
                name: "IX_StudentAttendances_StudentId_Date",
                table: "StudentAttendances");

            migrationBuilder.DropIndex(
                name: "IX_PersonBase_Email",
                table: "PersonBase");

            migrationBuilder.DropIndex(
                name: "IX_PersonBase_FirstName_LastName",
                table: "PersonBase");

            migrationBuilder.DropIndex(
                name: "IX_PersonBase_Phone",
                table: "PersonBase");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_EmployeeId_Month_Year",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_Parents_NationalId",
                table: "Parents");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_SentBy",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Leaves_Status",
                table: "Leaves");

            migrationBuilder.DropIndex(
                name: "IX_ExamTypes_TypeName",
                table: "ExamTypes");

            migrationBuilder.DropIndex(
                name: "IX_Exams_Unique_Setup",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_ExamResults_Unique_StudentSubject",
                table: "ExamResults");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmployeeNumber",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendances_EmployeeId_Date",
                table: "EmployeeAttendances");

            migrationBuilder.DropIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Books_Category",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_ISBN",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_Title",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_BookId_CopyNumber",
                table: "BookCopies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportSubscriptions",
                table: "TransportSubscriptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Routes",
                table: "Routes");

            migrationBuilder.DropIndex(
                name: "IX_Routes_RouteName",
                table: "Routes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Buses",
                table: "Buses");

            migrationBuilder.DropIndex(
                name: "IX_Buses_BusNumber",
                table: "Buses");

            migrationBuilder.DropIndex(
                name: "IX_Buses_PlateNumber",
                table: "Buses");

            migrationBuilder.DropColumn(
                name: "CostPerTerm",
                table: "Routes");

            migrationBuilder.DropColumn(
                name: "Stops",
                table: "Routes");

            migrationBuilder.RenameTable(
                name: "TransportSubscriptions",
                newName: "TransportSubscription");

            migrationBuilder.RenameTable(
                name: "Routes",
                newName: "Route");

            migrationBuilder.RenameTable(
                name: "Buses",
                newName: "Bus");

            migrationBuilder.RenameColumn(
                name: "Fine",
                table: "Loans",
                newName: "FineAmount");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscriptions_StudentId",
                table: "TransportSubscription",
                newName: "IX_TransportSubscription_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscriptions_RouteId",
                table: "TransportSubscription",
                newName: "IX_TransportSubscription_RouteId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscriptions_BusId",
                table: "TransportSubscription",
                newName: "IX_TransportSubscription_BusId");

            migrationBuilder.RenameColumn(
                name: "StartPoint",
                table: "Route",
                newName: "StartLocation");

            migrationBuilder.RenameColumn(
                name: "EndPoint",
                table: "Route",
                newName: "EndLocation");

            migrationBuilder.AlterColumn<string>(
                name: "WorkPhoneExtension",
                table: "Parents",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "EmployerAddress",
                table: "Parents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<long>(
                name: "SentByUserId",
                table: "Notifications",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Loans",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Active");

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "Loans",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<bool>(
                name: "FinePaid",
                table: "Loans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReturnCondition",
                table: "Loans",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MinGrade",
                table: "Exams",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MaxGrade",
                table: "Exams",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MarksObtained",
                table: "ExamResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AddColumn<int>(
                name: "Edition",
                table: "Books",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Books",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShelfLocation",
                table: "Books",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BookCopies",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Available");

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "BookCopies",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "BookCopies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PurchasePrice",
                table: "BookCopies",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SupervisorName",
                table: "Bus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Bus",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Active");

            migrationBuilder.AlterColumn<string>(
                name: "DriverContact",
                table: "Bus",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "Condition",
                table: "Bus",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsuranceExpiryDate",
                table: "Bus",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastMaintenanceDate",
                table: "Bus",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "Bus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextMaintenanceDate",
                table: "Bus",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Bus",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportSubscription",
                table: "TransportSubscription",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Route",
                table: "Route",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bus",
                table: "Bus",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_StudentId",
                table: "StudentFees",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendances_StudentId",
                table: "StudentAttendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmployeeId",
                table: "Payrolls",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SentByUserId",
                table: "Notifications",
                column: "SentByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_SubjectId",
                table: "Exams",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_StudentExamId",
                table: "ExamResults",
                column: "StudentExamId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendances_EmployeeId",
                table: "EmployeeAttendances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_BookId",
                table: "BookCopies",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bus_EntityBase_Id",
                table: "Bus",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_SentByUserId",
                table: "Notifications",
                column: "SentByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Route_EntityBase_Id",
                table: "Route",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscription_Bus_BusId",
                table: "TransportSubscription",
                column: "BusId",
                principalTable: "Bus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscription_EntityBase_Id",
                table: "TransportSubscription",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscription_Route_RouteId",
                table: "TransportSubscription",
                column: "RouteId",
                principalTable: "Route",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscription_Students_StudentId",
                table: "TransportSubscription",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bus_EntityBase_Id",
                table: "Bus");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_SentByUserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Route_EntityBase_Id",
                table: "Route");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscription_Bus_BusId",
                table: "TransportSubscription");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscription_EntityBase_Id",
                table: "TransportSubscription");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscription_Route_RouteId",
                table: "TransportSubscription");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportSubscription_Students_StudentId",
                table: "TransportSubscription");

            migrationBuilder.DropIndex(
                name: "IX_StudentFees_StudentId",
                table: "StudentFees");

            migrationBuilder.DropIndex(
                name: "IX_StudentAttendances_StudentId",
                table: "StudentAttendances");

            migrationBuilder.DropIndex(
                name: "IX_Payrolls_EmployeeId",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_SentByUserId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Exams_SubjectId",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_ExamResults_StudentExamId",
                table: "ExamResults");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendances_EmployeeId",
                table: "EmployeeAttendances");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_BookId",
                table: "BookCopies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportSubscription",
                table: "TransportSubscription");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Route",
                table: "Route");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bus",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "SentByUserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "FinePaid",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "ReturnCondition",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "Edition",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "ShelfLocation",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "PurchasePrice",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "InsuranceExpiryDate",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "LastMaintenanceDate",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "NextMaintenanceDate",
                table: "Bus");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "Bus");

            migrationBuilder.RenameTable(
                name: "TransportSubscription",
                newName: "TransportSubscriptions");

            migrationBuilder.RenameTable(
                name: "Route",
                newName: "Routes");

            migrationBuilder.RenameTable(
                name: "Bus",
                newName: "Buses");

            migrationBuilder.RenameColumn(
                name: "FineAmount",
                table: "Loans",
                newName: "Fine");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscription_StudentId",
                table: "TransportSubscriptions",
                newName: "IX_TransportSubscriptions_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscription_RouteId",
                table: "TransportSubscriptions",
                newName: "IX_TransportSubscriptions_RouteId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportSubscription_BusId",
                table: "TransportSubscriptions",
                newName: "IX_TransportSubscriptions_BusId");

            migrationBuilder.RenameColumn(
                name: "StartLocation",
                table: "Routes",
                newName: "StartPoint");

            migrationBuilder.RenameColumn(
                name: "EndLocation",
                table: "Routes",
                newName: "EndPoint");

            migrationBuilder.AlterColumn<string>(
                name: "WorkPhoneExtension",
                table: "Parents",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployerAddress",
                table: "Parents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Loans",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Active",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "Loans",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MinGrade",
                table: "Exams",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MaxGrade",
                table: "Exams",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MarksObtained",
                table: "ExamResults",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BookCopies",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Available",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Condition",
                table: "BookCopies",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "CostPerTerm",
                table: "Routes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Stops",
                table: "Routes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "SupervisorName",
                table: "Buses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Buses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Active",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "DriverContact",
                table: "Buses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportSubscriptions",
                table: "TransportSubscriptions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Routes",
                table: "Routes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Buses",
                table: "Buses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true,
                filter: "[Username] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_DueDate",
                table: "StudentFees",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_StudentId_AcademicYearId",
                table: "StudentFees",
                columns: new[] { "StudentId", "AcademicYearId" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_StudentId_IsPaid",
                table: "StudentFees",
                columns: new[] { "StudentId", "IsPaid" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendances_StudentId_Date",
                table: "StudentAttendances",
                columns: new[] { "StudentId", "Date" },
                unique: true,
                filter: "[StudentId] IS NOT NULL AND [Date] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_Email",
                table: "PersonBase",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_FirstName_LastName",
                table: "PersonBase",
                columns: new[] { "FirstName", "LastName" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_Phone",
                table: "PersonBase",
                column: "Phone");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmployeeId_Month_Year",
                table: "Payrolls",
                columns: new[] { "EmployeeId", "Month", "Year" },
                unique: true,
                filter: "[EmployeeId] IS NOT NULL AND [Month] IS NOT NULL AND [Year] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Parents_NationalId",
                table: "Parents",
                column: "NationalId",
                unique: true,
                filter: "[NationalId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SentBy",
                table: "Notifications",
                column: "SentBy");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_Status",
                table: "Leaves",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ExamTypes_TypeName",
                table: "ExamTypes",
                column: "TypeName",
                unique: true,
                filter: "[TypeName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_Unique_Setup",
                table: "Exams",
                columns: new[] { "SubjectId", "GradeId", "ExamTypeId", "AcademicYearId", "Term" },
                unique: true,
                filter: "[SubjectId] IS NOT NULL AND [GradeId] IS NOT NULL AND [ExamTypeId] IS NOT NULL AND [AcademicYearId] IS NOT NULL AND [Term] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_Unique_StudentSubject",
                table: "ExamResults",
                columns: new[] { "StudentExamId", "SubjectId" },
                unique: true,
                filter: "[StudentExamId] IS NOT NULL AND [SubjectId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeNumber",
                table: "Employees",
                column: "EmployeeNumber",
                unique: true,
                filter: "[EmployeeNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendances_EmployeeId_Date",
                table: "EmployeeAttendances",
                columns: new[] { "EmployeeId", "Date" },
                unique: true,
                filter: "[EmployeeId] IS NOT NULL AND [Date] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments",
                column: "DepartmentName",
                unique: true,
                filter: "[DepartmentName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Category",
                table: "Books",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Books_ISBN",
                table: "Books",
                column: "ISBN",
                unique: true,
                filter: "[ISBN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Title",
                table: "Books",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_BookId_CopyNumber",
                table: "BookCopies",
                columns: new[] { "BookId", "CopyNumber" },
                unique: true,
                filter: "[BookId] IS NOT NULL AND [CopyNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_RouteName",
                table: "Routes",
                column: "RouteName");

            migrationBuilder.CreateIndex(
                name: "IX_Buses_BusNumber",
                table: "Buses",
                column: "BusNumber",
                unique: true,
                filter: "[BusNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Buses_PlateNumber",
                table: "Buses",
                column: "PlateNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Buses_EntityBase_Id",
                table: "Buses",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_SentBy",
                table: "Notifications",
                column: "SentBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Routes_EntityBase_Id",
                table: "Routes",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscriptions_Buses_BusId",
                table: "TransportSubscriptions",
                column: "BusId",
                principalTable: "Buses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscriptions_EntityBase_Id",
                table: "TransportSubscriptions",
                column: "Id",
                principalTable: "EntityBase",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscriptions_Routes_RouteId",
                table: "TransportSubscriptions",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportSubscriptions_Students_StudentId",
                table: "TransportSubscriptions",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
