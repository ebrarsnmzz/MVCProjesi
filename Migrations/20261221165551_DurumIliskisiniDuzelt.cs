using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCProjesi.Migrations
{
    /// <inheritdoc />
    public partial class DurumIliskisiniDuzelt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_StatusLookups_StatusLookupId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_StatusLookupId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "StatusLookupId",
                table: "Araclar");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_StatusId",
                table: "Araclar",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_StatusLookups_StatusId",
                table: "Araclar",
                column: "StatusId",
                principalTable: "StatusLookups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_StatusLookups_StatusId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_StatusId",
                table: "Araclar");

            migrationBuilder.AddColumn<int>(
                name: "StatusLookupId",
                table: "Araclar",
                type: "INTEGER",
                nullable: true);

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
    }
}
