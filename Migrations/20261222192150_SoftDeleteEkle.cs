using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCProjesi.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Araclar",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Araclar");
        }
    }
}
