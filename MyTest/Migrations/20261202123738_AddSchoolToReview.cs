using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTest.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolToReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_SchoolId",
                table: "Reviews",
                column: "SchoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_School_SchoolId",
                table: "Reviews",
                column: "SchoolId",
                principalTable: "School",
                principalColumn: "SchoolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_School_SchoolId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_SchoolId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Reviews");
        }
    }
}
