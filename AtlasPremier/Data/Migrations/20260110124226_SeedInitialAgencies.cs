using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AtlasPremier.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialAgencies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agencies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgencyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PrimaryColorHex = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryColorHex = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupportEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agencies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Agencies",
                columns: new[] { "Id", "AgencyName", "IsActive", "LogoUrl", "PrimaryColorHex", "SecondaryColorHex", "Slug", "SupportEmail", "WebsiteUrl" },
                values: new object[,]
                {
                    { new Guid("a112b334-e555-4617-90f0-d75112678f9c"), "Horizon Travels", true, "/images/default-logo.png", "#7C3AED", "#F472B6", "horizon", "bookings@horizontravel.com", "" },
                    { new Guid("d288d646-c222-4217-80f0-c65112678f8b"), "Atlas Global Premier", true, "/images/default-logo.png", "#0F172A", "#38BDF8", "atlas-global", "vip-support@atlaspremier.com", "" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agencies_Slug",
                table: "Agencies",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agencies");
        }
    }
}
