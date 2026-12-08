using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentFeeLedger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBranchReceiptCounterRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "branch_receipt_counters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "branch_receipt_counters",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }
    }
}
