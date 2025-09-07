using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CadastroMercenarios.Migrations
{
    /// <inheritdoc />
    public partial class inicialcriate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Armas_TipoArma_tipoArmaIdTipoArma",
                table: "Armas");

            migrationBuilder.DropIndex(
                name: "IX_Armas_tipoArmaIdTipoArma",
                table: "Armas");

            migrationBuilder.DropColumn(
                name: "tipoArmaIdTipoArma",
                table: "Armas");

            migrationBuilder.RenameColumn(
                name: "IDArma",
                table: "Armas",
                newName: "IdArma");

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoTipoArma",
                table: "TipoArma",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeArmas",
                table: "TipoArma",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "NomeMerc",
                table: "Mercenario",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nacionalidade",
                table: "Mercenario",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tipoArma",
                table: "Armas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantidadeArmas",
                table: "TipoArma");

            migrationBuilder.DropColumn(
                name: "tipoArma",
                table: "Armas");

            migrationBuilder.RenameColumn(
                name: "IdArma",
                table: "Armas",
                newName: "IDArma");

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoTipoArma",
                table: "TipoArma",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NomeMerc",
                table: "Mercenario",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nacionalidade",
                table: "Mercenario",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "tipoArmaIdTipoArma",
                table: "Armas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Armas_tipoArmaIdTipoArma",
                table: "Armas",
                column: "tipoArmaIdTipoArma");

            migrationBuilder.AddForeignKey(
                name: "FK_Armas_TipoArma_tipoArmaIdTipoArma",
                table: "Armas",
                column: "tipoArmaIdTipoArma",
                principalTable: "TipoArma",
                principalColumn: "IdTipoArma");
        }
    }
}
