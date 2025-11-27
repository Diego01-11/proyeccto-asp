using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberiaApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateReservasToPlural : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reserva_Empleados_EmpleadoID",
                table: "Reserva");

            migrationBuilder.DropForeignKey(
                name: "FK_Reserva_Servicios_ServicioID",
                table: "Reserva");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reserva",
                table: "Reserva");

            migrationBuilder.RenameTable(
                name: "Reserva",
                newName: "Reservas");

            migrationBuilder.RenameIndex(
                name: "IX_Reserva_ServicioID",
                table: "Reservas",
                newName: "IX_Reservas_ServicioID");

            migrationBuilder.RenameIndex(
                name: "IX_Reserva_EmpleadoID",
                table: "Reservas",
                newName: "IX_Reservas_EmpleadoID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reservas",
                table: "Reservas",
                column: "ReservaID");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Empleados_EmpleadoID",
                table: "Reservas",
                column: "EmpleadoID",
                principalTable: "Empleados",
                principalColumn: "EmpleadoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Servicios_ServicioID",
                table: "Reservas",
                column: "ServicioID",
                principalTable: "Servicios",
                principalColumn: "ServicioID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Empleados_EmpleadoID",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Servicios_ServicioID",
                table: "Reservas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reservas",
                table: "Reservas");

            migrationBuilder.RenameTable(
                name: "Reservas",
                newName: "Reserva");

            migrationBuilder.RenameIndex(
                name: "IX_Reservas_ServicioID",
                table: "Reserva",
                newName: "IX_Reserva_ServicioID");

            migrationBuilder.RenameIndex(
                name: "IX_Reservas_EmpleadoID",
                table: "Reserva",
                newName: "IX_Reserva_EmpleadoID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reserva",
                table: "Reserva",
                column: "ReservaID");

            migrationBuilder.AddForeignKey(
                name: "FK_Reserva_Empleados_EmpleadoID",
                table: "Reserva",
                column: "EmpleadoID",
                principalTable: "Empleados",
                principalColumn: "EmpleadoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reserva_Servicios_ServicioID",
                table: "Reserva",
                column: "ServicioID",
                principalTable: "Servicios",
                principalColumn: "ServicioID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
