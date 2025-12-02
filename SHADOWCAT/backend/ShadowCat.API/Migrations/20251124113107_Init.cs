using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShadowCat.API.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastSeen = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    IsPhoneVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdentityKeyPublic = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SignedPreKeyPublic = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SignedPreKeySignature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SignedPreKeyId = table.Column<int>(type: "int", nullable: false),
                    ipAdress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreKeyBundles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreKeyBundles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreKeyBundles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OneTimePreKeys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreKeyBundleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PublicKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OneTimePreKeys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OneTimePreKeys_PreKeyBundles_PreKeyBundleId",
                        column: x => x.PreKeyBundleId,
                        principalTable: "PreKeyBundles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OneTimePreKeys_PreKeyBundleId",
                table: "OneTimePreKeys",
                column: "PreKeyBundleId");

            migrationBuilder.CreateIndex(
                name: "IX_OneTimePreKeys_PreKeyBundleId_IsUsed",
                table: "OneTimePreKeys",
                columns: new[] { "PreKeyBundleId", "IsUsed" });

            migrationBuilder.CreateIndex(
                name: "IX_PreKeyBundles_ExpiresAt",
                table: "PreKeyBundles",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_PreKeyBundles_UserId",
                table: "PreKeyBundles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PreKeyBundles_UserId_IsActive_ExpiresAt",
                table: "PreKeyBundles",
                columns: new[] { "UserId", "IsActive", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_LastSeen",
                table: "Users",
                column: "LastSeen");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OneTimePreKeys");

            migrationBuilder.DropTable(
                name: "PreKeyBundles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
