using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sprintApi.Migrations
{
    /// <inheritdoc />
    public partial class Nota_alterada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Unidade",
                table: "Notas");

            migrationBuilder.RenameColumn(
                name: "Valor",
                table: "Notas",
                newName: "Nota_Unidade_3");

            migrationBuilder.AddColumn<float>(
                name: "Nota_Unidade_1",
                table: "Notas",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Nota_Unidade_2",
                table: "Notas",
                type: "float",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nota_Unidade_1",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "Nota_Unidade_2",
                table: "Notas");

            migrationBuilder.RenameColumn(
                name: "Nota_Unidade_3",
                table: "Notas",
                newName: "Valor");

            migrationBuilder.AddColumn<string>(
                name: "Unidade",
                table: "Notas",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
