using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoLemon.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                table: "vehicles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_vehicles_OwnerUserId",
                table: "vehicles",
                column: "OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_vehicles_users_OwnerUserId",
                table: "vehicles",
                column: "OwnerUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vehicles_users_OwnerUserId",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "IX_vehicles_OwnerUserId",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "vehicles");
        }
    }
}
