using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignPatterns._01ChainOfResponsibility.Migrations
{
    /// <inheritdoc />
    public partial class mig1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MockTransactionGodEntities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MockTransactionId = table.Column<int>(type: "int", nullable: false),
                    CustomerFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerDesiredLoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CaseEmployeeFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcessResultDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MockTransactionGodEntities", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MockTransactionGodEntities_MockTransactionId",
                table: "MockTransactionGodEntities",
                column: "MockTransactionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MockTransactionGodEntities");
        }
    }
}
