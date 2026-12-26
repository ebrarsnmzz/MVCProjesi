using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCProjesi.Migrations
{
    /// <inheritdoc />
    public partial class DurumTablosuEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Araclar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusLookupId",
                table: "Araclar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StatusLookups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DurumAdi = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusLookups", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_StatusLookupId",
                table: "Araclar",
                column: "StatusLookupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_StatusLookups_StatusLookupId",
                table: "Araclar",
                column: "StatusLookupId",
                principalTable: "StatusLookups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_StatusLookups_StatusLookupId",
                table: "Araclar");

            migrationBuilder.DropTable(
                name: "StatusLookups");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_StatusLookupId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "StatusLookupId",
                table: "Araclar");
        }
    }
}
