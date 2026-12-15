using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Data.Migrations;

/// <inheritdoc />
public partial class _20261215192439_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Branch",
            columns: table => new
            {
                BranchId = table.Column<string>(type: "TEXT", nullable: false),
                BranchName = table.Column<string>(type: "TEXT", nullable: false),
                Address = table.Column<string>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branch", x => x.BranchId);
            });

        migrationBuilder.CreateTable(
            name: "Customer",
            columns: table => new
            {
                CustomerId = table.Column<string>(type: "TEXT", nullable: false),
                FirstName = table.Column<string>(type: "TEXT", nullable: false),
                LastName = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: true),
                ContactNumber = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customer", x => x.CustomerId);
            });

        migrationBuilder.CreateTable(
            name: "Service",
            columns: table => new
            {
                ServiceId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ServiceName = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Service", x => x.ServiceId);
            });

        migrationBuilder.CreateTable(
            name: "Appointment",
            columns: table => new
            {
                AppointmentId = table.Column<string>(type: "TEXT", nullable: false),
                CustomerId = table.Column<string>(type: "TEXT", nullable: false),
                BranchId = table.Column<string>(type: "TEXT", nullable: false),
                ServiceId = table.Column<int>(type: "INTEGER", nullable: false),
                Comment = table.Column<string>(type: "TEXT", nullable: true),
                StartAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                EndAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                AppointmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Duration = table.Column<int>(type: "INTEGER", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointment", x => x.AppointmentId);
                table.ForeignKey(
                    name: "FK_Appointment_Branch_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branch",
                    principalColumn: "BranchId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Appointment_Customer_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customer",
                    principalColumn: "CustomerId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Appointment_Service_ServiceId",
                    column: x => x.ServiceId,
                    principalTable: "Service",
                    principalColumn: "ServiceId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_BranchId",
            table: "Appointment",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_CustomerId",
            table: "Appointment",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointment_ServiceId",
            table: "Appointment",
            column: "ServiceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointment");

        migrationBuilder.DropTable(
            name: "Branch");

        migrationBuilder.DropTable(
            name: "Customer");

        migrationBuilder.DropTable(
            name: "Service");
    }
}
