using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMSA.Data.Migrations
{
    /// <inheritdoc />
    public partial class StdDeptAsDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StdDeptAs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    DeptId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StdDeptAs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StdDeptAs_Dept_DeptId",
                        column: x => x.DeptId,
                        principalTable: "Dept",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StdDeptAs_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StdDeptAs_DeptId",
                table: "StdDeptAs",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_StdDeptAs_StudentId",
                table: "StdDeptAs",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StdDeptAs");
        }
    }
}
