using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminPanel.Migrations
{
    /// <inheritdoc />
    public partial class Gallery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Galleries_Galleries_GalleriesGalleryId",
                table: "Galleries");

            migrationBuilder.DropIndex(
                name: "IX_Galleries_GalleriesGalleryId",
                table: "Galleries");

            migrationBuilder.DropColumn(
                name: "GalleriesGalleryId",
                table: "Galleries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GalleriesGalleryId",
                table: "Galleries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Galleries_GalleriesGalleryId",
                table: "Galleries",
                column: "GalleriesGalleryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Galleries_Galleries_GalleriesGalleryId",
                table: "Galleries",
                column: "GalleriesGalleryId",
                principalTable: "Galleries",
                principalColumn: "GalleryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
