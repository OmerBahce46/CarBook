using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UdemyCarBooks.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class migsecond : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Abouts",
                newName: "AboutID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AboutID",
                table: "Abouts",
                newName: "Id");
        }
    }
}
