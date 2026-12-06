using CollectionVhs.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollectionVhs.Api.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261204015800_AddDiapo3FilmDetails")]
public partial class AddDiapo3FilmDetails : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE `Films`
            SET
                `ReleaseYear` = CASE `Id`
                    WHEN 28 THEN 1993
                    WHEN 47 THEN 1997
                END,
                `Director` = 'Steven Spielberg',
                `CastMembers` = CASE `Id`
                    WHEN 28 THEN 'Sam Neill, Laura Dern, Jeff Goldblum'
                    WHEN 47 THEN 'Jeff Goldblum, Julianne Moore, Pete Postlethwaite'
                END,
                `ImageBlobName` = CASE `Id`
                    WHEN 28 THEN 'Diapo3/images/Jurassic_Park.jpg'
                    WHEN 47 THEN 'Diapo3/images/Le_Monde_perdu_Jurassic_Park.jpg'
                END
            WHERE `Id` IN (28, 47)
                AND `CategoryId` = 1;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE `Films`
            SET
                `ReleaseYear` = NULL,
                `Director` = NULL,
                `CastMembers` = NULL,
                `ImageBlobName` = NULL
            WHERE `Id` IN (28, 47)
                AND `CategoryId` = 1;
            """);
    }
}
