using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace React_ApiTemplate.Server.Migrations
{
    /// <inheritdoc />
    public partial class addedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StateAbrev",
                table: "StateCodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StateAbrev",
                table: "StateCodes");
        }
    }
}
