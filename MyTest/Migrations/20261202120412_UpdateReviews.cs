using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTest.Migrations
{
    /// <inheritdoc />
    public partial class UpdateReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Student_HomeTeacher_HomeTeacherId",
                table: "Student");

            migrationBuilder.AlterColumn<int>(
                name: "HomeTeacherId",
                table: "Student",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Student_HomeTeacher_HomeTeacherId",
                table: "Student",
                column: "HomeTeacherId",
                principalTable: "HomeTeacher",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Student_HomeTeacher_HomeTeacherId",
                table: "Student");

            migrationBuilder.AlterColumn<int>(
                name: "HomeTeacherId",
                table: "Student",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_HomeTeacher_HomeTeacherId",
                table: "Student",
                column: "HomeTeacherId",
                principalTable: "HomeTeacher",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
