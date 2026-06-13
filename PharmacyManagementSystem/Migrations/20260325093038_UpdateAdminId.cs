using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9999);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Contact", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "0000000000", "admin@pharmacy.com", "System Admin", "$2a$11$JhnFxCgnYQbCAjbGkIbvVuzfvKGqZ9Cb0BPrFmCDz4U5YrmT.jDRO", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Contact", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 9999, "0000000000", "admin@pharmacy.com", "System Admin", "$2a$11$3NfrEW9FKzeSUoMa1mzAb.C8kM5CzGfSQkQQ2I4/rmb1q2m7JL57i", 0 });
        }
    }
}
