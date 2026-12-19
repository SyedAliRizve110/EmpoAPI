using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Empo.EmployeeService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeMigration16_MultiTenantAndRegularization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Address_AddressId",
                schema: "employee",
                table: "Employee");

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Phone",
                keyColumn: "Id",
                keyValue: new Guid("22191c8f-6ba1-477a-bfd7-43daac6fa2bc"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("30f6262e-0b43-481a-a284-3f060c924525"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("364b4583-c5cf-468e-a269-fbef8e683738"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("eaaf0947-b11c-4c4c-ad36-66facc063803"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role_Permission",
                keyColumn: "Id",
                keyValue: new Guid("0a396c94-6ded-4a69-a472-8c8968a957b1"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role_Permission",
                keyColumn: "Id",
                keyValue: new Guid("812a175a-4342-44cb-95c4-11914d3038eb"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role_Permission",
                keyColumn: "Id",
                keyValue: new Guid("a127cfbf-7643-4905-b5b1-0a2cb6766cd1"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role_Permission",
                keyColumn: "Id",
                keyValue: new Guid("b759aee7-aeb8-429c-ac1a-31e203c38c96"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Employee",
                keyColumn: "Id",
                keyValue: new Guid("31f29e8c-1ccb-400b-99f8-9d03194ebc23"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("7845a4bc-aebb-4627-b307-558342fab6b5"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("8be3f794-30f4-485d-907a-78f389884cda"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("e01e7324-2d10-45ed-b8b7-a15ced9320c5"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("f5079067-b225-4a2f-a876-ce01cc41f6cf"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c"));

            migrationBuilder.DeleteData(
                schema: "employee",
                table: "Address",
                keyColumn: "Id",
                keyValue: new Guid("0f45a845-485c-41c6-a2e8-ede512c2cba5"));

            migrationBuilder.DropColumn(
                name: "EmployeeRole",
                schema: "employee",
                table: "Employee");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "WorkHistory",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsTenantOwner",
                schema: "employee",
                table: "User",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "User",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Role_Permission",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Role",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "RefreshToken",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Phone",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "LeaveType",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "LeaveRequest",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Holiday",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "EmployeeLeaveBalance",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "EmployeeBank",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "AddressId",
                schema: "employee",
                table: "Employee",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Employee",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Education",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Designation",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Department",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Branch",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "AutoClockedOutAtUtc",
                schema: "employee",
                table: "Attendence",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ClockInLatitude",
                schema: "employee",
                table: "Attendence",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ClockInLongitude",
                schema: "employee",
                table: "Attendence",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ClockOutLatitude",
                schema: "employee",
                table: "Attendence",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ClockOutLongitude",
                schema: "employee",
                table: "Attendence",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoClockedOut",
                schema: "employee",
                table: "Attendence",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRegularized",
                schema: "employee",
                table: "Attendence",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Attendence",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "employee",
                table: "Address",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "AttendanceRegularization",
                schema: "employee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttendanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    RequestedClockInTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    RequestedClockOutTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateModifieed = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceRegularization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceRegularization_Attendence_AttendanceId",
                        column: x => x.AttendanceId,
                        principalSchema: "employee",
                        principalTable: "Attendence",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttendanceRegularization_Employee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "employee",
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmailVerificationOtp",
                schema: "employee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    OtpHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateModifieed = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailVerificationOtp", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tenant",
                schema: "employee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Slug = table.Column<string>(type: "text", nullable: false),
                    Industry = table.Column<string>(type: "text", nullable: true),
                    TimeZoneId = table.Column<string>(type: "text", nullable: true),
                    IsSetupCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateModifieed = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenant", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                schema: "employee",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_TenantId",
                schema: "employee",
                table: "User",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularization_AttendanceId",
                schema: "employee",
                table: "AttendanceRegularization",
                column: "AttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularization_EmployeeId",
                schema: "employee",
                table: "AttendanceRegularization",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularization_TenantId_EmployeeId_Date",
                schema: "employee",
                table: "AttendanceRegularization",
                columns: new[] { "TenantId", "EmployeeId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerificationOtp_Email",
                schema: "employee",
                table: "EmailVerificationOtp",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_Slug",
                schema: "employee",
                table: "Tenant",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Address_AddressId",
                schema: "employee",
                table: "Employee",
                column: "AddressId",
                principalSchema: "employee",
                principalTable: "Address",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_User_Tenant_TenantId",
                schema: "employee",
                table: "User",
                column: "TenantId",
                principalSchema: "employee",
                principalTable: "Tenant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Address_AddressId",
                schema: "employee",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Tenant_TenantId",
                schema: "employee",
                table: "User");

            migrationBuilder.DropTable(
                name: "AttendanceRegularization",
                schema: "employee");

            migrationBuilder.DropTable(
                name: "EmailVerificationOtp",
                schema: "employee");

            migrationBuilder.DropTable(
                name: "Tenant",
                schema: "employee");

            migrationBuilder.DropIndex(
                name: "IX_User_Email",
                schema: "employee",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_TenantId",
                schema: "employee",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "WorkHistory");

            migrationBuilder.DropColumn(
                name: "IsTenantOwner",
                schema: "employee",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Role_Permission");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "RefreshToken");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Phone");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "LeaveType");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "LeaveRequest");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Holiday");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "EmployeeLeaveBalance");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "EmployeeBank");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Education");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Designation");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Department");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Branch");

            migrationBuilder.DropColumn(
                name: "AutoClockedOutAtUtc",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "ClockInLatitude",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "ClockInLongitude",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "ClockOutLatitude",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "ClockOutLongitude",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "IsAutoClockedOut",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "IsRegularized",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Attendence");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "employee",
                table: "Address");

            migrationBuilder.AlterColumn<Guid>(
                name: "AddressId",
                schema: "employee",
                table: "Employee",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmployeeRole",
                schema: "employee",
                table: "Employee",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Address",
                columns: new[] { "Id", "Address1", "Address2", "City", "Country", "CreatedBy", "DateCreated", "DateModifieed", "ModifiedBy", "State", "ZipCode" },
                values: new object[] { new Guid("0f45a845-485c-41c6-a2e8-ede512c2cba5"), "22k/5b", "Kareli", "Prayagraj", "India", new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000000"), "UP", "211016" });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Permission",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateModifieed", "Description", "IsActive", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("7845a4bc-aebb-4627-b307-558342fab6b5"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Employee Permission", true, new Guid("00000000-0000-0000-0000-000000000000"), "Employee.Get" },
                    { new Guid("8be3f794-30f4-485d-907a-78f389884cda"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Employee Permission", true, new Guid("00000000-0000-0000-0000-000000000000"), "Employee.Update" },
                    { new Guid("e01e7324-2d10-45ed-b8b7-a15ced9320c5"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Employee Permission", true, new Guid("00000000-0000-0000-0000-000000000000"), "Employee.Create" },
                    { new Guid("f5079067-b225-4a2f-a876-ce01cc41f6cf"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Employee Permission", true, new Guid("00000000-0000-0000-0000-000000000000"), "Employee.List" }
                });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Role",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateModifieed", "Description", "IsActive", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("30f6262e-0b43-481a-a284-3f060c924525"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Department based access", true, new Guid("00000000-0000-0000-0000-000000000000"), "Manager" },
                    { new Guid("364b4583-c5cf-468e-a269-fbef8e683738"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "self service access", true, new Guid("00000000-0000-0000-0000-000000000000"), "Employee" },
                    { new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Full access", true, new Guid("00000000-0000-0000-0000-000000000000"), "Admin" },
                    { new Guid("eaaf0947-b11c-4c4c-ad36-66facc063803"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Partial access", true, new Guid("00000000-0000-0000-0000-000000000000"), "HR" }
                });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Employee",
                columns: new[] { "Id", "AddressId", "BranchId", "CreatedBy", "DateCreated", "DateModifieed", "DateOfBirth", "DepartmentId", "DesignationId", "Email", "EmployeeRole", "FirstName", "IsActive", "LastName", "ModifiedBy" },
                values: new object[] { new Guid("31f29e8c-1ccb-400b-99f8-9d03194ebc23"), new Guid("0f45a845-485c-41c6-a2e8-ede512c2cba5"), null, new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 2, 1), null, null, "alirizvi9721@gmail.com", 1, "Mohd", true, "Ali Rizvi", new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Role_Permission",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateModifieed", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("0a396c94-6ded-4a69-a472-8c8968a957b1"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("7845a4bc-aebb-4627-b307-558342fab6b5"), new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c") },
                    { new Guid("812a175a-4342-44cb-95c4-11914d3038eb"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("e01e7324-2d10-45ed-b8b7-a15ced9320c5"), new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c") },
                    { new Guid("a127cfbf-7643-4905-b5b1-0a2cb6766cd1"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("8be3f794-30f4-485d-907a-78f389884cda"), new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c") },
                    { new Guid("b759aee7-aeb8-429c-ac1a-31e203c38c96"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000000"), new Guid("f5079067-b225-4a2f-a876-ce01cc41f6cf"), new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c") }
                });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "Phone",
                columns: new[] { "Id", "CountryCode", "CreatedBy", "DateCreated", "DateModifieed", "EmployeeId", "ModifiedBy", "Number" },
                values: new object[] { new Guid("22191c8f-6ba1-477a-bfd7-43daac6fa2bc"), "+91", new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("31f29e8c-1ccb-400b-99f8-9d03194ebc23"), new Guid("00000000-0000-0000-0000-000000000000"), "9721974817" });

            migrationBuilder.InsertData(
                schema: "employee",
                table: "User",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateModifieed", "Email", "EmailConfirmed", "EmployeeId", "IsActive", "LastLoginAt", "ModifiedBy", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "UserName" },
                values: new object[] { new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@empo.com", true, new Guid("31f29e8c-1ccb-400b-99f8-9d03194ebc23"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), "$2a$12$GHDrilbduUGPyqdyNMuueOz2ervhawUXCCkF32Ve2.Ezpq2M2yuga", "9721974817", true, new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c"), "admin1" });

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Address_AddressId",
                schema: "employee",
                table: "Employee",
                column: "AddressId",
                principalSchema: "employee",
                principalTable: "Address",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
