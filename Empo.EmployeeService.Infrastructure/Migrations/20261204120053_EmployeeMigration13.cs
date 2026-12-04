using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Empo.EmployeeService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeMigration13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Holiday_Branch_BranchId",
                schema: "employee",
                table: "Holiday");

            migrationBuilder.DropIndex(
                name: "IX_Holiday_BranchId",
                schema: "employee",
                table: "Holiday");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "employee",
                table: "Holiday");

            migrationBuilder.DropColumn(
                name: "IsOptional",
                schema: "employee",
                table: "Holiday");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "employee",
                table: "Holiday",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOptional",
                schema: "employee",
                table: "Holiday",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Holiday_BranchId",
                schema: "employee",
                table: "Holiday",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Holiday_Branch_BranchId",
                schema: "employee",
                table: "Holiday",
                column: "BranchId",
                principalSchema: "employee",
                principalTable: "Branch",
                principalColumn: "Id");
        }
    }
}
