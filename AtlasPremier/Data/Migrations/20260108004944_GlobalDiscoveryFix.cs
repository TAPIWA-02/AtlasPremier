using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtlasPremier.Data.Migrations
{
    /// <inheritdoc />
    public partial class GlobalDiscoveryFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoPath",
                table: "Tenants");

            

            migrationBuilder.AddColumn<bool>(
                name: "IsGlobalFeatured",
                table: "Tours",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPremiumOnly",
                table: "Tours",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Province",
                table: "Tours",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsGlobalFeatured",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "IsPremiumOnly",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "Province",
                table: "Tours");

            migrationBuilder.AddColumn<string>(
                name: "LogoPath",
                table: "Tenants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenantId",
                table: "Tenants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
