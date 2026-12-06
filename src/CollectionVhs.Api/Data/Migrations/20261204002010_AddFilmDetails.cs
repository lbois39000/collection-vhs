using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollectionVhs.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFilmDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Director",
                table: "Films",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageBlobName",
                table: "Films",
                type: "varchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE `Films`
                SET `Director` = CASE `Id`
                    WHEN 1 THEN 'Ridley Scott'
                    WHEN 23 THEN 'Steven Spielberg'
                    WHEN 24 THEN 'Steven Spielberg'
                    WHEN 25 THEN 'Steven Spielberg'
                END,
                `ImageBlobName` = CASE `Id`
                    WHEN 1 THEN 'Diapo2/images/1492_Christophe_Colomb.jpg'
                    WHEN 23 THEN 'Diapo2/images/Indiana_Jones_et_la_Derniere_Croisade.jpg'
                    WHEN 24 THEN 'Diapo2/images/Indiana_Jones_et_le_Temple_maudit.jpg'
                    WHEN 25 THEN 'Diapo2/images/Indiana_Jones_et_les_Aventuriers_de_l_arche_perdue.jpg'
                END
                WHERE `Id` IN (1, 23, 24, 25);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Director",
                table: "Films");

            migrationBuilder.DropColumn(
                name: "ImageBlobName",
                table: "Films");
        }
    }
}
