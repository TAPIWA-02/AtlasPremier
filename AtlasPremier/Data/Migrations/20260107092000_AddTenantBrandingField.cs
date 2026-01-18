using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtlasPremier.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantBrandingField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ColorScheme",
                table: "Tenants",
                newName: "ThemeColor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ThemeColor",
                table: "Tenants",
                newName: "ColorScheme");
        }
    }
}
