using Microsoft.EntityFrameworkCore.Migrations;

namespace SLV.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InternLowPrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternHighPrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternLowPrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternHighPrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextFirst = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextSecond = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextThird = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
