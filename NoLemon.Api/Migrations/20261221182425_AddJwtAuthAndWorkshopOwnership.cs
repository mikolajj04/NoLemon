using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoLemon.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddJwtAuthAndWorkshopOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                table: "workshops",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_workshops_Name_City_Address",
                table: "workshops",
                columns: new[] { "Name", "City", "Address" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_workshops_OwnerUserId",
                table: "workshops",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_workshops_users_OwnerUserId",
                table: "workshops",
                column: "OwnerUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_workshops_users_OwnerUserId",
                table: "workshops");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropIndex(
                name: "IX_workshops_Name_City_Address",
                table: "workshops");

            migrationBuilder.DropIndex(
                name: "IX_workshops_OwnerUserId",
                table: "workshops");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "workshops");
        }
    }
}
