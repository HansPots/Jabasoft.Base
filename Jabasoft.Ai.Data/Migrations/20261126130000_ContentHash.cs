using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jabasoft.Ai.Data.Migrations
{
    /// <summary>
    /// Kolom ContentHash (SHA-256 van de inhoud) in SearchDocuments, zodat de broker een ongewijzigd bestand niet
    /// opnieuw embedt. Met de hand geschreven (geen dotnet-ef op deze machine). De tabel wordt opnieuw opgebouwd in
    /// plaats van een AddColumn: die zet de kolom achteraan, en de afspraak is belangrijke velden eerst en de datums
    /// als laatste. Alle rijen en hun Id blijven behouden.
    /// </summary>
    [DbContext(typeof(AiDbContext))]
    [Migration("20261126130000_ContentHash")]
    public partial class ContentHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE dbo.SearchDocuments_nieuw (
                    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SearchDocuments_nieuw PRIMARY KEY,
                    Project      NVARCHAR(1000) NOT NULL,
                    FilePath     NVARCHAR(1000) NOT NULL,
                    Model        NVARCHAR(200)  NOT NULL,
                    ContentHash  NVARCHAR(64)   NULL,
                    Content      NVARCHAR(MAX)  NOT NULL,
                    Embedding    NVARCHAR(MAX)  NOT NULL,
                    CreatedAtUtc DATETIME2      NOT NULL,
                    UpdatedAtUtc DATETIME2      NOT NULL);

                SET IDENTITY_INSERT dbo.SearchDocuments_nieuw ON;
                INSERT INTO dbo.SearchDocuments_nieuw (Id, Project, FilePath, Model, ContentHash, Content, Embedding, CreatedAtUtc, UpdatedAtUtc)
                SELECT Id, Project, FilePath, Model, NULL, Content, Embedding, CreatedAtUtc, UpdatedAtUtc FROM dbo.SearchDocuments;
                SET IDENTITY_INSERT dbo.SearchDocuments_nieuw OFF;

                DROP TABLE dbo.SearchDocuments;
                EXEC sp_rename 'dbo.SearchDocuments_nieuw', 'SearchDocuments';
                EXEC sp_rename 'dbo.PK_SearchDocuments_nieuw', 'PK_SearchDocuments', 'OBJECT';
                CREATE UNIQUE INDEX IX_SearchDocuments_Project_FilePath ON dbo.SearchDocuments (Project, FilePath);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ContentHash", table: "SearchDocuments");
        }
    }
}
