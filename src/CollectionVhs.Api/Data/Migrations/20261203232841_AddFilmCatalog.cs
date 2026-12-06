using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace CollectionVhs.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFilmCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Films",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Films", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Films_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Films_CategoryId",
                table: "Films",
                column: "CategoryId");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Aventures et épopées" },
                    { 2, "Action" },
                    { 3, "Science-fiction" },
                    { 4, "Séries et spectacles" },
                    { 5, "Animation" },
                    { 6, "Drames" },
                    { 7, "Horreur" },
                    { 8, "Thrillers et films policiers" },
                    { 9, "Comédies" },
                    { 10, "Comédies dramatiques" }
                });

            migrationBuilder.InsertData(
                table: "Films",
                columns: new[] { "Id", "Title", "Price", "CategoryId" },
                values: new object[,]
                {
                    { 1, "1492 : Christophe Colomb", 8.44m, 1 },
                    { 2, "58 minutes pour vivre", 5.00m, 2 },
                    { 3, "Abyss", 17.00m, 3 },
                    { 4, "Au revoir à jamais", 6.00m, 2 },
                    { 5, "Bédos-Robin / Palmade Laroque", 5.00m, 4 },
                    { 6, "Bernard et Bianca", 2.00m, 5 },
                    { 7, "Bob le bricoleur", 2.00m, 5 },
                    { 8, "Boogie Nights", 2.04m, 6 },
                    { 9, "Coluche", 20.62m, 4 },
                    { 10, "Cube", 6.00m, 3 },
                    { 11, "Danse avec les loups", null, 1 },
                    { 12, "Dracula", 18.26m, 7 },
                    { 13, "Elephant Man", 2.00m, 6 },
                    { 14, "Élie et Dieudonné", null, 4 },
                    { 15, "Ennemis rapprochés", 5.13m, 8 },
                    { 16, "Freddy sort de la nuit", 11.87m, 7 },
                    { 17, "Freddy 3 : Les Griffes du cauchemar", 10.00m, 7 },
                    { 18, "Gazon maudit", 8.11m, 9 },
                    { 19, "Germinal", null, 6 },
                    { 20, "Get Shorty", 3.00m, 9 },
                    { 21, "Gladiator", 3.98m, 1 },
                    { 22, "In & Out", 2.00m, 9 },
                    { 23, "Indiana Jones et la Dernière Croisade", 5.00m, 1 },
                    { 24, "Indiana Jones et le Temple maudit", 5.00m, 1 },
                    { 25, "Indiana Jones et les Aventuriers de l'arche perdue", 5.00m, 1 },
                    { 26, "Jerry Maguire", 2.00m, 10 },
                    { 27, "JF partagerait appartement", 2.00m, 8 },
                    { 28, "Jurassic Park", 10.49m, 1 },
                    { 29, "L'Arme fatale 1 2 3", 7.21m, 2 },
                    { 30, "L'armée des 12 singes", 3.65m, 3 },
                    { 31, "coffret Alien", 20.56m, 7 },
                    { 32, "L'Arme fatale 1 2 3 4", 15.00m, 2 },
                    { 33, "L'Associé du diable", 2.00m, 8 },
                    { 34, "L'Homme au masque de fer", null, 1 },
                    { 35, "L'Idéaliste", null, 8 },
                    { 36, "La folie des grandeurs", 9.90m, 9 },
                    { 37, "La haine", 17.72m, 6 },
                    { 38, "La Liste de Schindler", null, 6 },
                    { 39, "La mouche", 6.18m, 7 },
                    { 40, "La Mutante", null, 7 },
                    { 41, "La Vérité si je mens !", 8.71m, 9 },
                    { 42, "La vie est belle", 2.00m, 10 },
                    { 43, "Le Cinquième Élément", 2.00m, 3 },
                    { 44, "Le Dîner de cons", 7.10m, 9 },
                    { 45, "Le fabuleux destin d'Amelie Poulain", 3.99m, 9 },
                    { 46, "Le Grand Bleu", null, 6 },
                    { 47, "Le Monde perdu : Jurassic Park", 4.68m, 1 },
                    { 48, "Les Affranchis", 3.00m, 8 },
                    { 49, "Les Anges gardiens", null, 9 },
                    { 50, "Les Deschiens", 10.85m, 4 },
                    { 51, "Les Griffes de la nuit", 12.00m, 7 },
                    { 52, "Mister Bean", 4.13m, 4 },
                    { 53, "Les Mystérieuses Cités d'or (volumes 1 à 10)", 35.00m, 5 },
                    { 54, "Mort sur le Nil", 5.34m, 8 },
                    { 55, "Paparazzi", 12.33m, 9 },
                    { 56, "Pédale douce", null, 9 },
                    { 57, "Point Break", 8.00m, 2 },
                    { 58, "Raison et sentiments", null, 6 },
                    { 59, "Ridicule", null, 6 },
                    { 60, "Scream", 7.19m, 7 },
                    { 61, "Seven", 6.10m, 8 },
                    { 62, "Sleepers", 6.00m, 8 },
                    { 63, "Sexcrimes", 2.00m, 8 },
                    { 64, "She's So Lovely", 6.00m, 6 },
                    { 65, "Speed", null, 2 },
                    { 66, "Spice World", null, 9 },
                    { 67, "Star Wars : L'Empire contre-attaque", 10.00m, 3 },
                    { 68, "Star Wars : La Guerre des étoiles", 10.00m, 3 },
                    { 69, "Star Wars : Le Retour du Jedi", 10.00m, 3 },
                    { 70, "Star Wars: la menace fantome", 30.88m, 3 },
                    { 71, "Taxi", 2.00m, 2 },
                    { 72, "The Game", 6.00m, 8 },
                    { 73, "Titanic", 9.20m, 6 },
                    { 74, "Tout sur ma mère", null, 10 },
                    { 75, "Trainspotting", 8.66m, 10 },
                    { 76, "True Lies", null, 2 },
                    { 77, "True Romance", 12.00m, 8 },
                    { 78, "Youngblood", 2.00m, 6 },
                    { 79, "USUAL SUSPECTS", 2.00m, 8 },
                    { 80, "coffre X Files saisosn 2", 36.00m, 4 },
                    { 81, "Pédale douce", 6.17m, 9 },
                    { 82, "Un poisson nommé Wanda", 8.49m, 9 },
                    { 83, "X File les film", 4.00m, 3 },
                    { 84, "8mm", 7.08m, 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Films");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
