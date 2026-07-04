using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biblioteka.Migrations
{
    /// <inheritdoc />
    public partial class InitSQLite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Administratorzy",
                columns: table => new
                {
                    id_admina = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    login = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    haslo = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administratorzy", x => x.id_admina);
                });

            migrationBuilder.CreateTable(
                name: "Czytelnicy",
                columns: table => new
                {
                    id_czytelnika = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    imie = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    nazwisko = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Czytelnicy", x => x.id_czytelnika);
                });

            migrationBuilder.CreateTable(
                name: "Ksiazki",
                columns: table => new
                {
                    id_ksiazki = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    tytul = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    autor = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    rok_wydania = table.Column<int>(type: "INTEGER", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    liczba_egzemplarzy = table.Column<int>(type: "INTEGER", nullable: false),
                    dostepne = table.Column<int>(type: "INTEGER", nullable: false),
                    kategoria = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    skrocony_opis = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    opis = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ksiazki", x => x.id_ksiazki);
                });

            migrationBuilder.CreateTable(
                name: "Wypozyczenia",
                columns: table => new
                {
                    id_wypozyczenia = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    id_czytelnika = table.Column<int>(type: "INTEGER", nullable: false),
                    id_ksiazki = table.Column<int>(type: "INTEGER", nullable: false),
                    data_wypozyczenia = table.Column<DateTime>(type: "TEXT", nullable: false),
                    data_zwrotu = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wypozyczenia", x => x.id_wypozyczenia);
                    table.ForeignKey(
                        name: "FK_Wypozyczenia_Czytelnicy_id_czytelnika",
                        column: x => x.id_czytelnika,
                        principalTable: "Czytelnicy",
                        principalColumn: "id_czytelnika",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Wypozyczenia_Ksiazki_id_ksiazki",
                        column: x => x.id_ksiazki,
                        principalTable: "Ksiazki",
                        principalColumn: "id_ksiazki",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Administratorzy_login",
                table: "Administratorzy",
                column: "login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Czytelnicy_email",
                table: "Czytelnicy",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ksiazki_ISBN",
                table: "Ksiazki",
                column: "ISBN",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wypozyczenia_id_czytelnika",
                table: "Wypozyczenia",
                column: "id_czytelnika");

            migrationBuilder.CreateIndex(
                name: "IX_Wypozyczenia_id_ksiazki",
                table: "Wypozyczenia",
                column: "id_ksiazki");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Administratorzy");

            migrationBuilder.DropTable(
                name: "Wypozyczenia");

            migrationBuilder.DropTable(
                name: "Czytelnicy");

            migrationBuilder.DropTable(
                name: "Ksiazki");
        }
    }
}
