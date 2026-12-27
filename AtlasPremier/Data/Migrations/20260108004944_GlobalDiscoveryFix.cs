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
            // LogoPath only exists in databases created before the migrations were rewritten,
            // so a new database has nothing to drop here.
            migrationBuilder.Sql(
                "IF COL_LENGTH(N'Tenants', N'LogoPath') IS NOT NULL ALTER TABLE [Tenants] DROP COLUMN [LogoPath];");

            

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
