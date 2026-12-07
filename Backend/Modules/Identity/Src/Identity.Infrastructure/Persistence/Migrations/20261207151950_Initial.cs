using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Identity.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207151950_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "identity");

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                concurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetRoles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<string>(type: "text", nullable: false),
                firstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                lastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                tokenVersion = table.Column<int>(type: "integer", nullable: false),
                userName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                emailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                passwordHash = table.Column<string>(type: "text", nullable: true),
                securityStamp = table.Column<string>(type: "text", nullable: true),
                concurrencyStamp = table.Column<string>(type: "text", nullable: true),
                phoneNumber = table.Column<string>(type: "text", nullable: true),
                phoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                twoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                lockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                lockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                accessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetUsers", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                roleId = table.Column<string>(type: "text", nullable: false),
                claimType = table.Column<string>(type: "text", nullable: true),
                claimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetRoleClaims", x => x.id);
                table.ForeignKey(
                    name: "fK_AspNetRoleClaims_AspNetRoles_roleId",
                    column: x => x.roleId,
                    principalSchema: "identity",
                    principalTable: "AspNetRoles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                userId = table.Column<string>(type: "text", nullable: false),
                claimType = table.Column<string>(type: "text", nullable: true),
                claimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetUserClaims", x => x.id);
                table.ForeignKey(
                    name: "fK_AspNetUserClaims_AspNetUsers_userId",
                    column: x => x.userId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            schema: "identity",
            columns: table => new
            {
                loginProvider = table.Column<string>(type: "text", nullable: false),
                providerKey = table.Column<string>(type: "text", nullable: false),
                providerDisplayName = table.Column<string>(type: "text", nullable: true),
                userId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetUserLogins", x => new { x.loginProvider, x.providerKey });
                table.ForeignKey(
                    name: "fK_AspNetUserLogins_AspNetUsers_userId",
                    column: x => x.userId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            schema: "identity",
            columns: table => new
            {
                userId = table.Column<string>(type: "text", nullable: false),
                roleId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetUserRoles", x => new { x.userId, x.roleId });
                table.ForeignKey(
                    name: "fK_AspNetUserRoles_AspNetRoles_roleId",
                    column: x => x.roleId,
                    principalSchema: "identity",
                    principalTable: "AspNetRoles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fK_AspNetUserRoles_AspNetUsers_userId",
                    column: x => x.userId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            schema: "identity",
            columns: table => new
            {
                userId = table.Column<string>(type: "text", nullable: false),
                loginProvider = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_AspNetUserTokens", x => new { x.userId, x.loginProvider, x.name });
                table.ForeignKey(
                    name: "fK_AspNetUserTokens_AspNetUsers_userId",
                    column: x => x.userId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "refreshTokens",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                userId = table.Column<string>(type: "text", nullable: false),
                tokenHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                createdAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                revokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revocationReason = table.Column<int>(type: "integer", nullable: false),
                replacedByTokenId = table.Column<Guid>(type: "uuid", nullable: true),
                replacedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ipAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                userAgent = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pK_refreshTokens", x => x.id);
                table.ForeignKey(
                    name: "fK_refreshTokens_refreshTokens_replacedByTokenId",
                    column: x => x.replacedByTokenId,
                    principalSchema: "identity",
                    principalTable: "refreshTokens",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fK_refreshTokens_users_userId",
                    column: x => x.userId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "iX_AspNetRoleClaims_roleId",
            schema: "identity",
            table: "AspNetRoleClaims",
            column: "roleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "identity",
            table: "AspNetRoles",
            column: "normalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "iX_AspNetUserClaims_userId",
            schema: "identity",
            table: "AspNetUserClaims",
            column: "userId");

        migrationBuilder.CreateIndex(
            name: "iX_AspNetUserLogins_userId",
            schema: "identity",
            table: "AspNetUserLogins",
            column: "userId");

        migrationBuilder.CreateIndex(
            name: "iX_AspNetUserRoles_roleId",
            schema: "identity",
            table: "AspNetUserRoles",
            column: "roleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "identity",
            table: "AspNetUsers",
            column: "normalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "identity",
            table: "AspNetUsers",
            column: "normalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshToken_ExpiresAt",
            schema: "identity",
            table: "refreshTokens",
            column: "expiresAt");

        migrationBuilder.CreateIndex(
            name: "IX_RefreshToken_TokenHash",
            schema: "identity",
            table: "refreshTokens",
            column: "tokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshToken_UserId",
            schema: "identity",
            table: "refreshTokens",
            column: "userId");

        migrationBuilder.CreateIndex(
            name: "iX_refreshTokens_replacedByTokenId",
            schema: "identity",
            table: "refreshTokens",
            column: "replacedByTokenId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "refreshTokens",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetRoles",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUsers",
            schema: "identity");
    }
}
