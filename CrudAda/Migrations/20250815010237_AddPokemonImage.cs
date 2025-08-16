using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudAda.Migrations
{
    /// <inheritdoc />
    public partial class AddPokemonImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagemPath",
                table: "Pokemons",
                type: "TEXT",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagemPath",
                table: "Pokemons");
        }
    }
}
