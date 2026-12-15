using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TecnoFix.Migrations
{
    /// <inheritdoc />
    public partial class PobladoDatosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Activo", "Descripcion", "Nombre", "Precio" },
                values: new object[,]
                {
                    { -12, false, "Diagnostico y reparacion", "Reparacion de impresoras", 130.00m },
                    { -11, true, "Instalacion de almacenamiento", "Cambio de disco duro", 200.00m },
                    { -10, true, "Instalacion y configuracion de redes", "Configuracion de redes WiFi", 90.00m },
                    { -9, true, "Limpieza de componentes internos", "Limpieza interna de computadora", 70.00m },
                    { -8, true, "Recuperacion de informacion", "Recuperacion de archivos", 120.00m },
                    { -7, true, "Sustitucion de pantalla", "Cambio de pantalla de celular", 350.00m },
                    { -6, true, "Revision y mantenimiento general", "Mantenimiento de Smart TV", 180.00m },
                    { -5, true, "Instalacion de software", "Instalacion de programas", 60.00m },
                    { -4, true, "Reparacion de componentes", "Reparacion de placa electronica", 250.00m },
                    { -3, true, "Revision de fallas del dispositivo", "Diagnostico de celular", 50.00m },
                    { -2, true, "Limpieza y mantenimiento preventivo", "Mantenimiento de laptop", 150.00m },
                    { -1, true, "Formateo e instalacion del sistema", "Formateo de computadora", 100.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Activo_Precio",
                table: "Servicios",
                columns: new[] { "Activo", "Precio" });

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Nombre",
                table: "Servicios",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Precio",
                table: "Servicios",
                column: "Precio");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_Estado",
                table: "OrdenesServicio",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_FechaIngreso",
                table: "OrdenesServicio",
                column: "FechaIngreso");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Nombre",
                table: "Clientes",
                column: "Nombre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Servicios_Activo_Precio",
                table: "Servicios");

            migrationBuilder.DropIndex(
                name: "IX_Servicios_Nombre",
                table: "Servicios");

            migrationBuilder.DropIndex(
                name: "IX_Servicios_Precio",
                table: "Servicios");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_Estado",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_FechaIngreso",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Nombre",
                table: "Clientes");

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -12);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -11);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -10);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -9);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -8);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -7);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -6);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -5);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -4);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -3);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Servicios",
                keyColumn: "Id",
                keyValue: -1);
        }
    }
}
