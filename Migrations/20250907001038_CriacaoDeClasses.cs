using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CadastroMercenarios.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoDeClasses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Equipamentos",
                columns: table => new
                {
                    IdEquipamento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescricaoEquipamento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QntEquip = table.Column<int>(type: "int", nullable: false),
                    TipoEquipamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipamentos", x => x.IdEquipamento);
                });

            migrationBuilder.CreateTable(
                name: "Mercenario",
                columns: table => new
                {
                    IdMerc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AltMerc = table.Column<float>(type: "real", nullable: false),
                    PesoMerc = table.Column<float>(type: "real", nullable: false),
                    Nacionalidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomeMerc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstiloLuta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PericiaArmas = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mercenario", x => x.IdMerc);
                });

            migrationBuilder.CreateTable(
                name: "Missao",
                columns: table => new
                {
                    IdMissao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeMissao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalMissao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescricaoMissao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataMissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecompensaMissao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GravidadeMissao = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Missao", x => x.IdMissao);
                });

            migrationBuilder.CreateTable(
                name: "TipoArma",
                columns: table => new
                {
                    IdTipoArma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescricaoTipoArma = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoArma", x => x.IdTipoArma);
                });

            migrationBuilder.CreateTable(
                name: "Armas",
                columns: table => new
                {
                    IDArma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescricaoArma = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tipoArmaIdTipoArma = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armas", x => x.IDArma);
                    table.ForeignKey(
                        name: "FK_Armas_TipoArma_tipoArmaIdTipoArma",
                        column: x => x.tipoArmaIdTipoArma,
                        principalTable: "TipoArma",
                        principalColumn: "IdTipoArma");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Armas_tipoArmaIdTipoArma",
                table: "Armas",
                column: "tipoArmaIdTipoArma");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Armas");

            migrationBuilder.DropTable(
                name: "Equipamentos");

            migrationBuilder.DropTable(
                name: "Mercenario");

            migrationBuilder.DropTable(
                name: "Missao");

            migrationBuilder.DropTable(
                name: "TipoArma");
        }
    }
}
