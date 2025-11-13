using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealTimeCollaborativeApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSessionIdToSubmission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
      name: "SessionId",
      table: "Submission",
      type: "uuid", // hoặc type phù hợp nếu bạn dùng integer
      nullable: true);

            // Thêm foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_Submission_Session_SessionId",
                table: "Submission",
                column: "SessionId",
                principalTable: "Session",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull
            );
        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
     name: "FK_Submission_Session_SessionId",
     table: "Submission");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "Submission");
        }
    }
}
