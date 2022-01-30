using Microsoft.EntityFrameworkCore.Migrations;

namespace EmpWebApp.Migrations
{
    public partial class Supplier_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierCode = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    SupplierType = table.Column<string>(type: "nvarchar(20)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
