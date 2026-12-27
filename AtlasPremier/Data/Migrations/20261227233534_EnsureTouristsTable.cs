using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtlasPremier.Data.Migrations
{
    /// <summary>
    /// The Tourist model was added without a migration that creates its table, so a new database
    /// had no Tourists table. This creates it only where it is missing.
    /// </summary>
    public partial class EnsureTouristsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[Tourists]', N'U') IS NULL
    CREATE TABLE [Tourists] (
        [Id] int NOT NULL IDENTITY(1, 1),
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [PassportNumber] nvarchar(max) NOT NULL,
        [Nationality] nvarchar(max) NOT NULL,
        [DateOfBirth] datetime2 NOT NULL,
        [TenantId] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Tourists] PRIMARY KEY ([Id])
    );");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Left empty on purpose: the table may have existed before this migration,
            // and dropping it would delete traveler records.
        }
    }
}
