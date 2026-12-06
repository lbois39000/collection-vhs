using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollectionVhs.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFilmProductionDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CastMembers",
                table: "Films",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReleaseYear",
                table: "Films",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE `Films`
                SET `ReleaseYear` = CASE `Id`
                    WHEN 1 THEN 1992
                    WHEN 23 THEN 1989
                    WHEN 24 THEN 1984
                    WHEN 25 THEN 1981
                END,
                `CastMembers` = CASE `Id`
                    WHEN 1 THEN 'Gérard Depardieu, Armand Assante, Sigourney Weaver'
                    WHEN 23 THEN 'Harrison Ford, Sean Connery, Alison Doody'
                    WHEN 24 THEN 'Harrison Ford, Kate Capshaw, Ke Huy Quan'
                    WHEN 25 THEN 'Harrison Ford, Karen Allen, Paul Freeman'
                END
                WHERE `Id` IN (1, 23, 24, 25);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CastMembers",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "ReleaseYear",
                table: "Films");
        }
    }
}
