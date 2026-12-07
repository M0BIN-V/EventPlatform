using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Files.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207151413_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "files");

        migrationBuilder.CreateTable(
            name: "storedFiles",
            schema: "files",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                ownerUserId = table.Column<string>(type: "text", nullable: false),
                objectKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                contentType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                fileName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                sizeBytes = table.Column<long>(type: "bigint", nullable: false),
                ownerType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ownerId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                purpose = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                createdAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                isPrivate = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_storedFiles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "uploadSessions",
            schema: "files",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                fileId = table.Column<Guid>(type: "uuid", nullable: false),
                createdByUserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                purpose = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ownerType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ownerId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                declaredContentType = table.Column<string>(type: "character varying(255)", unicode: false, maxLength: 255, nullable: false),
                declaredSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                incomingKey = table.Column<string>(type: "character varying(1024)", unicode: false, maxLength: 1024, nullable: false),
                status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                rejectionReason = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: true),
                expiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                createdAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_uploadSessions", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "iX_uploadSessions_fileId",
            schema: "files",
            table: "uploadSessions",
            column: "fileId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "iX_uploadSessions_incomingKey",
            schema: "files",
            table: "uploadSessions",
            column: "incomingKey",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "storedFiles",
            schema: "files");

        migrationBuilder.DropTable(
            name: "uploadSessions",
            schema: "files");
    }
}
