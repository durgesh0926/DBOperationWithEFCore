using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBOperationWithEFCoreApp.Migrations
{
    /// <inheritdoc />
    public partial class addnewtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalaryDetailId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SalaryDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salary = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryDetails", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_SalaryDetailId",
                table: "Employees",
                column: "SalaryDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_SalaryDetails_SalaryDetailId",
                table: "Employees",
                column: "SalaryDetailId",
                principalTable: "SalaryDetails",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_SalaryDetails_SalaryDetailId",
                table: "Employees");

            migrationBuilder.DropTable(
                name: "SalaryDetails");

            migrationBuilder.DropIndex(
                name: "IX_Employees_SalaryDetailId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SalaryDetailId",
                table: "Employees");
        }
    }
}
