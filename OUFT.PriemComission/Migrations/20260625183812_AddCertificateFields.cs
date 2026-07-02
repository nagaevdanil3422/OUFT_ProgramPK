using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OUFT.PriemComission.Migrations
{
    /// <inheritdoc />
    public partial class AddCertificateFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CertificateIssueDate",
                table: "Applications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificateIssuedBy",
                table: "Applications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificateNumber",
                table: "Applications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificateSeries",
                table: "Applications",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificateIssueDate",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "CertificateIssuedBy",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "CertificateNumber",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "CertificateSeries",
                table: "Applications");
        }
    }
}
