using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineLearning.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addCertificateId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CertificateId",
                table: "Certificates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificateId",
                table: "Certificates");
        }
    }
}
