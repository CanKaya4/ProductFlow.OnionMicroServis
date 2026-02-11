using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Product.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig_init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ProductCode = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedDate", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("888d8fcc-01c9-44e9-ba3f-e7d40e925677"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Teknoloji" },
                    { new Guid("8f75b3b7-1b11-464d-b156-cc85bfd5827b"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Araç Aksesuar" },
                    { new Guid("c1cc4aa4-34cd-4521-b556-b0bda41a6fc4"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Erkek Giyim" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedDate", "Description", "ImageUrl", "IsActive", "Name", "Price", "ProductCode", "Quantity", "Slug", "UpdateDate" },
                values: new object[,]
                {
                    { new Guid("2ce54963-16b0-4782-8ad0-f0eb3932a2d7"), new Guid("8f75b3b7-1b11-464d-b156-cc85bfd5827b"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Universal uyumlu, yıkanabilir", "https://images.pexels.com/photos/5625479/pexels-photo-5625479.jpeg", false, "Oto Koltuk Kılıfı Seti", 1599m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 15, "oto-koltuk-kilifi-seti", null },
                    { new Guid("3a9b38aa-b14c-4395-827e-840d8a8f035b"), new Guid("8f75b3b7-1b11-464d-b156-cc85bfd5827b"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Havalandırma ızgarasına takılabilir", "https://images.pexels.com/photos/1708769/pexels-photo-1708769.jpeg", false, "Araç İçi Telefon Tutucu", 249m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 40, "arac-ici-telefon-tutucu", null },
                    { new Guid("49ff6714-386c-42d9-8742-15dce7d38833"), new Guid("888d8fcc-01c9-44e9-ba3f-e7d40e925677"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Intel® Raptor Lake Core™ i7-13620H 10C/16T; 24MB L3; E-CORE Max 3.60GHZ P-CORE Max 4.90 GHZ; 45W", "https://images.pexels.com/photos/33125275/pexels-photo-33125275.jpeg", false, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 39.99m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 10, "monster-notebook-16-gb-ram-rtx-3050-8gb-ddr6", null },
                    { new Guid("5c1181b1-1f59-44f9-934c-04fa5b3ea21e"), new Guid("888d8fcc-01c9-44e9-ba3f-e7d40e925677"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Apple M1 işlemci, 8 GB RAM, 256 GB SSD", "https://images.pexels.com/photos/19012037/pexels-photo-19012037.jpeg", false, "MacBook Air M1", 34999m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 5, "macbook-air-m1", null },
                    { new Guid("6bb1b2f2-b3cd-4728-bb5e-e5466f2cf28d"), new Guid("c1cc4aa4-34cd-4521-b556-b0bda41a6fc4"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Slim fit, %100 pamuk, günlük kullanım", "https://images.pexels.com/photos/12446409/pexels-photo-12446409.jpeg", false, "Erkek Basic Pamuk Tişört", 299m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 50, "erkek-basic-pamuk-tisort", null },
                    { new Guid("6d5700f9-19df-4edf-bbf3-0ff6c49086a1"), new Guid("c1cc4aa4-34cd-4521-b556-b0bda41a6fc4"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Regular fit, esnek kumaş", "https://images.pexels.com/photos/2897533/pexels-photo-2897533.jpeg", false, "Erkek Kot Pantolon", 899m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 30, "erkek-kot-pantolon", null },
                    { new Guid("83814b22-8da8-49be-892b-d87a72676788"), new Guid("888d8fcc-01c9-44e9-ba3f-e7d40e925677"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Intel Core i5, 16 GB RAM, RTX 3050 Ti", "https://images.pexels.com/photos/19012051/pexels-photo-19012051.jpeg", false, "ASUS TUF Gaming F15", 32999m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 6, "asus-tuf-gaming-f15", null },
                    { new Guid("8cd2beb1-bfca-4656-858d-d1b9183042ef"), new Guid("8f75b3b7-1b11-464d-b156-cc85bfd5827b"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Katlanabilir, çok gözlü", "https://images.pexels.com/photos/29807866/pexels-photo-29807866.jpeg", false, "Araç Bagaj Organizer", 499m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 25, "arac-bagaj-organizer", null },
                    { new Guid("be3f0b53-e83e-42e6-b67e-f2175f2ed0b9"), new Guid("c1cc4aa4-34cd-4521-b556-b0bda41a6fc4"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kışlık, polar iç astar", "https://images.pexels.com/photos/15213206/pexels-photo-15213206.jpeg", false, "Erkek Kapüşonlu Sweatshirt", 1199m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 20, "erkek-kapusonlu-sweatshirt", null },
                    { new Guid("c76a0448-81fe-4640-8c1f-a9ead417aa7c"), new Guid("888d8fcc-01c9-44e9-ba3f-e7d40e925677"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Intel Core i5, 8 GB RAM, 512 GB SSD", "https://images.pexels.com/photos/19012056/pexels-photo-19012056.jpeg", false, "Lenovo IdeaPad 3", 21999m, "Monster Notebook 16 GB RAM RTX 3050 8GM DDR6", 12, "lenovo-ideapad-3", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
