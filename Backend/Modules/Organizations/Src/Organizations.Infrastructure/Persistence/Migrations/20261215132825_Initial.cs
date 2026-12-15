using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Organizations.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261215132825_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "organization");

        migrationBuilder.CreateTable(
            name: "organizations",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                fileId = table.Column<Guid>(type: "uuid", nullable: true),
                pendingFileId = table.Column<Guid>(type: "uuid", nullable: true),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                creatorUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_organizations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "organizationMemberShips",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                organizationId = table.Column<Guid>(type: "uuid", nullable: false),
                userId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_organizationMemberShips", x => x.id);
                table.ForeignKey(
                    name: "fK_organizationMemberShips_organizations_organizationId",
                    column: x => x.organizationId,
                    principalSchema: "organization",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "iX_organizationMemberShips_organizationId_userId",
            schema: "organization",
            table: "organizationMemberShips",
            columns: new[] { "organizationId", "userId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "iX_organizations_slug",
            schema: "organization",
            table: "organizations",
            column: "slug",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "organizationMemberShips",
            schema: "organization");

        migrationBuilder.DropTable(
            name: "organizations",
            schema: "organization");
    }
}
