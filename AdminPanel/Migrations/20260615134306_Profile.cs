using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminPanel.Migrations
{
    /// <inheritdoc />
    public partial class Profile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Profiles",
                columns: table => new
                {
                    ProfileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileAbout = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileAboutDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileProjects = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileMail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileSocialMedia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileSocialMedia2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileSocialMedia3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileSocialMedia4 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.ProfileId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Profiles");
        }
    }
}
