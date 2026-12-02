using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DSW_3P_PF_76712.Migrations
{
    /// <inheritdoc />
    public partial class QuitarImagenUrlProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "Productos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "Productos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
