using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GasStation.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fuels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Price = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fuels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    TankVolume = table.Column<int>(type: "INTEGER", nullable: false),
                    IsTruck = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    FuelTypeId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_Fuels_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalTable: "Fuels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Fuels",
                columns: new[] { "Id", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "АИ-92", 42.299999999999997 },
                    { 2, "АИ-92+", 43.299999999999997 },
                    { 3, "АИ-95", 45.899999999999999 },
                    { 4, "АИ-95+", 46.899999999999999 },
                    { 5, "АИ-98", 48.100000000000001 },
                    { 6, "АИ-100", 51.799999999999997 },
                    { 7, "ДТ", 46.299999999999997 },
                    { 8, "Пропан", 20.899999999999999 }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "FuelTypeId", "Name", "TankVolume" },
                values: new object[] { 1, 1, "Ford Focus", 90 });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_FuelTypeId",
                table: "Cars",
                column: "FuelTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Fuels");
        }
    }
}
