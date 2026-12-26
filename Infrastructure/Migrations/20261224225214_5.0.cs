using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _50 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_AspNetUsers_ApplicationUserId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_ApplicationUserId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "IdentityUserId",
                table: "Teams",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            // En una sola sentencia: MySQL no deja quitar la clave primaria mientras la usa la clave foránea de TeamId.
            migrationBuilder.Sql("ALTER TABLE `TeamPokemons` DROP PRIMARY KEY, ADD PRIMARY KEY (`TeamId`, `Order`);");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_IdentityUserId",
                table: "Teams",
                column: "IdentityUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_AspNetUsers_IdentityUserId",
                table: "Teams",
                column: "IdentityUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_AspNetUsers_IdentityUserId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_IdentityUserId",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "IdentityUserId",
                table: "Teams",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Teams",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            // En una sola sentencia: MySQL no deja quitar la clave primaria mientras la usa la clave foránea de TeamId.
            migrationBuilder.Sql("ALTER TABLE `TeamPokemons` DROP PRIMARY KEY, ADD PRIMARY KEY (`TeamId`, `PokemonSpecieId`);");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_ApplicationUserId",
                table: "Teams",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_AspNetUsers_ApplicationUserId",
                table: "Teams",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
