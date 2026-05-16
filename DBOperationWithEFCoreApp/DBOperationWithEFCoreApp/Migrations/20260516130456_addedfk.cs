using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBOperationWithEFCoreApp.Migrations
{
    /// <inheritdoc />
    public partial class addedfk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_SalaryDetails_SalaryDetailId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_SalaryDetailId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SalaryDetailId",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "SalaryDetailSId",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_SalaryDetailSId",
                table: "Employees",
                column: "SalaryDetailSId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_SalaryDetails_SalaryDetailSId",
                table: "Employees",
                column: "SalaryDetailSId",
                principalTable: "SalaryDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_SalaryDetails_SalaryDetailSId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_SalaryDetailSId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SalaryDetailSId",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "SalaryDetailId",
                table: "Employees",
                type: "int",
                nullable: true);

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
    }
}
