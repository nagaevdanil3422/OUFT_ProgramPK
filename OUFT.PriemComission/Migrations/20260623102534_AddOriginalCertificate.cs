using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OUFT.PriemComission.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginalCertificate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasOriginalCertificate",
                table: "Applications",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasOriginalCertificate",
                table: "Applications");
        }
    }
}
