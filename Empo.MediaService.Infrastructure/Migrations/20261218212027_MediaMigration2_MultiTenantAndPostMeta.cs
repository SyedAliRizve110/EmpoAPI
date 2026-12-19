using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Empo.MediaService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MediaMigration2_MultiTenantAndPostMeta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "ProfilePicture",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "PostMedia",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "PostLike",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "PostComment",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsPinned",
                schema: "media",
                table: "Post",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PostType",
                schema: "media",
                table: "Post",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "Post",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "media",
                table: "Document",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "ProfilePicture");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "PostMedia");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "PostLike");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "PostComment");

            migrationBuilder.DropColumn(
                name: "IsPinned",
                schema: "media",
                table: "Post");

            migrationBuilder.DropColumn(
                name: "PostType",
                schema: "media",
                table: "Post");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "Post");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "media",
                table: "Document");
        }
    }
}
