using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConstructionCRM.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderDocumentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "OrderDocuments",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "OrderDocuments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "OrderDocuments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrderDocuments");
        }
    }
}
