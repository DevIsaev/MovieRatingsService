using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieRatingsService.Infrastructure.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Review_UserId_MovieId",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Rating_UserId_MovieId",
                table: "Rating");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_UserId_MovieId",
                table: "Review",
                columns: new[] { "UserId", "MovieId" },
                unique: true,
                filter: "\"Status\" = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_UserId_MovieId",
                table: "Rating",
                columns: new[] { "UserId", "MovieId" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Admin_Username",
                table: "Admin",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Username",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Review_UserId_MovieId",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Rating_UserId_MovieId",
                table: "Rating");

            migrationBuilder.DropIndex(
                name: "IX_Admin_Username",
                table: "Admin");

            migrationBuilder.CreateIndex(
                name: "IX_Review_UserId_MovieId",
                table: "Review",
                columns: new[] { "UserId", "MovieId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rating_UserId_MovieId",
                table: "Rating",
                columns: new[] { "UserId", "MovieId" },
                unique: true);
        }
    }
}
