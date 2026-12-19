using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class StoreBookingUnitPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "Bookings",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            // Older bookings only have the tour's price at migration time.
            migrationBuilder.Sql("""
                UPDATE b
                SET b.UnitPrice = t.Price
                FROM Bookings AS b
                INNER JOIN Tours AS t ON t.Id = b.TourId
                WHERE b.UnitPrice IS NULL;
                """);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "Bookings",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "Bookings");
        }
    }
}
