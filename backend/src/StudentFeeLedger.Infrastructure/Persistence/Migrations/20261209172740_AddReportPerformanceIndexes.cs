using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentFeeLedger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReportPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_payments_BranchId_PaidAt",
                table: "payments",
                columns: new[] { "BranchId", "PaidAt" });

            migrationBuilder.CreateIndex(
                name: "IX_payment_reversals_ReversedAt",
                table: "payment_reversals",
                column: "ReversedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_payments_BranchId_PaidAt",
                table: "payments");

            migrationBuilder.DropIndex(
                name: "IX_payment_reversals_ReversedAt",
                table: "payment_reversals");
        }
    }
}
