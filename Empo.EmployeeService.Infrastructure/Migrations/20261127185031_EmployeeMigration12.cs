using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Empo.EmployeeService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeMigration12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarryForwardAllowed",
                schema: "employee",
                table: "LeaveType");

            migrationBuilder.DropColumn(
                name: "MaxCarryForwardDays",
                schema: "employee",
                table: "LeaveType");

            migrationBuilder.DropColumn(
                name: "RequiresApproval",
                schema: "employee",
                table: "LeaveType");

            migrationBuilder.DropColumn(
                name: "CarriedForward",
                schema: "employee",
                table: "EmployeeLeaveBalance");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CarryForwardAllowed",
                schema: "employee",
                table: "LeaveType",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaxCarryForwardDays",
                schema: "employee",
                table: "LeaveType",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresApproval",
                schema: "employee",
                table: "LeaveType",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "CarriedForward",
                schema: "employee",
                table: "EmployeeLeaveBalance",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
