using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppEncuesta.Data.Migrations
{
    /// <inheritdoc />
    public partial class inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "opciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "votos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Legajo = table.Column<int>(type: "int", nullable: false),
                    NombreAlumno = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpcionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_votos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_votos_opciones_OpcionId",
                        column: x => x.OpcionId,
                        principalTable: "opciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_votos_OpcionId",
                table: "votos",
                column: "OpcionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "votos");

            migrationBuilder.DropTable(
                name: "opciones");
        }
    }
}
