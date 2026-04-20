using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduSystem.Migrations
{
    /// <inheritdoc />
    public partial class birinchi_555 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AloqaXabarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ism = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Xabar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OqilganMi = table.Column<bool>(type: "bit", nullable: false),
                    SpamMi = table.Column<bool>(type: "bit", nullable: false),
                    YuborilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AloqaXabarlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fakultetlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Dekani = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tavsif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RasmUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fakultetlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TizimSozlamalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kalit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Qiymat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OzgartirilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TizimSozlamalari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Yangiliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Mazmun = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RasmUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FaolMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yangiliklar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Yonalishlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kodi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FakultetId = table.Column<int>(type: "int", nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yonalishlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Yonalishlar_Fakultetlar_FakultetId",
                        column: x => x.FakultetId,
                        principalTable: "Fakultetlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Guruhlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    YonalishId = table.Column<int>(type: "int", nullable: false),
                    Kurs = table.Column<int>(type: "int", nullable: false),
                    Semestr = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guruhlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guruhlar_Yonalishlar_YonalishId",
                        column: x => x.YonalishId,
                        principalTable: "Yonalishlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ism = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Familiya = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FaceIdData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RasmUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuruhId = table.Column<int>(type: "int", nullable: true),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TelegramId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Guruhlar_GuruhId",
                        column: x => x.GuruhId,
                        principalTable: "Guruhlar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditLoglari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoydalanuvchiId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Harakat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jadval = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EskiQiymat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YangiQiymat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpManzil = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLoglari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLoglari_AspNetUsers_FoydalanuvchiId",
                        column: x => x.FoydalanuvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChatXabarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JonatuvchiId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    QabulluvchiId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Matn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FaylUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OqilganMi = table.Column<bool>(type: "bit", nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: true),
                    GuruhChatMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatXabarlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatXabarlari_AspNetUsers_JonatuvchiId",
                        column: x => x.JonatuvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatXabarlari_AspNetUsers_QabulluvchiId",
                        column: x => x.QabulluvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kodi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kredit = table.Column<int>(type: "int", nullable: false),
                    Semestr = table.Column<int>(type: "int", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OqituvchiId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Tavsif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RasmUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuruhId = table.Column<int>(type: "int", nullable: true),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fanlar_AspNetUsers_OqituvchiId",
                        column: x => x.OqituvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Fanlar_Guruhlar_GuruhId",
                        column: x => x.GuruhId,
                        principalTable: "Guruhlar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Baholar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ball = table.Column<int>(type: "int", nullable: false),
                    MaxBall = table.Column<int>(type: "int", nullable: false),
                    Sana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Baholar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Baholar_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Baholar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DarsJadvallari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    GuruhId = table.Column<int>(type: "int", nullable: false),
                    Kun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BoshlanishVaqti = table.Column<TimeSpan>(type: "time", nullable: false),
                    TugashVaqti = table.Column<TimeSpan>(type: "time", nullable: false),
                    Xona = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DarsJadvallari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DarsJadvallari_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DarsJadvallari_Guruhlar_GuruhId",
                        column: x => x.GuruhId,
                        principalTable: "Guruhlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DarsMateriallari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FaylUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mazmun = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    YuklaganId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KorishlarSoni = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DarsMateriallari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DarsMateriallari_AspNetUsers_YuklaganId",
                        column: x => x.YuklaganId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DarsMateriallari_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Davomatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    Sana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Keldi = table.Column<bool>(type: "bit", nullable: false),
                    KechQoldi = table.Column<bool>(type: "bit", nullable: false),
                    FaceIdOrqali = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Davomatlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Davomatlar_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Davomatlar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Elonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Mazmun = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MualllifId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: true),
                    TelegramgaYuborildi = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RasmUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Elonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Elonlar_AspNetUsers_MualllifId",
                        column: x => x.MualllifId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Elonlar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LaboratoriyaIshlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Talablar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OqituvchiId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaboratoriyaIshlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaboratoriyaIshlari_AspNetUsers_OqituvchiId",
                        column: x => x.OqituvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratoriyaIshlari_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OnlineDarslar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    ZoomYakiMeetLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YozuvUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoshlanishVaqti = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TugashVaqti = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FaolMi = table.Column<bool>(type: "bit", nullable: false),
                    OqituvchiId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnlineDarslar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnlineDarslar_AspNetUsers_OqituvchiId",
                        column: x => x.OqituvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnlineDarslar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Testlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    VaqtDaqiqa = table.Column<int>(type: "int", nullable: false),
                    UrinishlarSoni = table.Column<int>(type: "int", nullable: false),
                    BoshlanishVaqti = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TugashVaqti = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FaceIdKerak = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Testlar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Topshiriqlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sarlavha = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FanId = table.Column<int>(type: "int", nullable: false),
                    OqituvchiId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MaxBall = table.Column<int>(type: "int", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Topshiriqlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Topshiriqlar_AspNetUsers_OqituvchiId",
                        column: x => x.OqituvchiId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Topshiriqlar_Fanlar_FanId",
                        column: x => x.FanId,
                        principalTable: "Fanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LaboratoriyaJavoblari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LaboratoriyaIshiId = table.Column<int>(type: "int", nullable: false),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    KodMazmuniYaFaylUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Natija = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ball = table.Column<int>(type: "int", nullable: true),
                    OqituvchiFikri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YuborilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tekshirilgan = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaboratoriyaJavoblari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaboratoriyaJavoblari_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratoriyaJavoblari_LaboratoriyaIshlari_LaboratoriyaIshiId",
                        column: x => x.LaboratoriyaIshiId,
                        principalTable: "LaboratoriyaIshlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FaceIdLoglari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TestId = table.Column<int>(type: "int", nullable: true),
                    MosKeldi = table.Column<bool>(type: "bit", nullable: false),
                    Sabab = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpManzil = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Qurilma = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaceIdLoglari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FaceIdLoglari_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FaceIdLoglari_Testlar_TestId",
                        column: x => x.TestId,
                        principalTable: "Testlar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TestNatijalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Ball = table.Column<int>(type: "int", nullable: false),
                    MaxBall = table.Column<int>(type: "int", nullable: false),
                    BoshlanganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TugaganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FaceIdMosKeldi = table.Column<bool>(type: "bit", nullable: false),
                    Bloklangan = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestNatijalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestNatijalari_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestNatijalari_Testlar_TestId",
                        column: x => x.TestId,
                        principalTable: "Testlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestSavollar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Savol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    Ball = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestSavollar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestSavollar_Testlar_TestId",
                        column: x => x.TestId,
                        principalTable: "Testlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TopshiriqJavoblari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TopshiriqId = table.Column<int>(type: "int", nullable: false),
                    TalabaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FaylUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ball = table.Column<int>(type: "int", nullable: true),
                    OqituvchiFikri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlagiatFoizi = table.Column<double>(type: "float", nullable: false),
                    YuborilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tekshirilgan = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopshiriqJavoblari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopshiriqJavoblari_AspNetUsers_TalabaId",
                        column: x => x.TalabaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TopshiriqJavoblari_Topshiriqlar_TopshiriqId",
                        column: x => x.TopshiriqId,
                        principalTable: "Topshiriqlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestJavoblar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Javob = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TogriBi = table.Column<bool>(type: "bit", nullable: false),
                    SavolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestJavoblar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestJavoblar_TestSavollar_SavolId",
                        column: x => x.SavolId,
                        principalTable: "TestSavollar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_GuruhId",
                table: "AspNetUsers",
                column: "GuruhId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLoglari_FoydalanuvchiId",
                table: "AuditLoglari",
                column: "FoydalanuvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_Baholar_FanId",
                table: "Baholar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_Baholar_TalabaId",
                table: "Baholar",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatXabarlari_JonatuvchiId",
                table: "ChatXabarlari",
                column: "JonatuvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatXabarlari_QabulluvchiId",
                table: "ChatXabarlari",
                column: "QabulluvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_DarsJadvallari_FanId",
                table: "DarsJadvallari",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_DarsJadvallari_GuruhId",
                table: "DarsJadvallari",
                column: "GuruhId");

            migrationBuilder.CreateIndex(
                name: "IX_DarsMateriallari_FanId",
                table: "DarsMateriallari",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_DarsMateriallari_YuklaganId",
                table: "DarsMateriallari",
                column: "YuklaganId");

            migrationBuilder.CreateIndex(
                name: "IX_Davomatlar_FanId",
                table: "Davomatlar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_Davomatlar_TalabaId",
                table: "Davomatlar",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_Elonlar_FanId",
                table: "Elonlar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_Elonlar_MualllifId",
                table: "Elonlar",
                column: "MualllifId");

            migrationBuilder.CreateIndex(
                name: "IX_FaceIdLoglari_TalabaId",
                table: "FaceIdLoglari",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_FaceIdLoglari_TestId",
                table: "FaceIdLoglari",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_Fanlar_GuruhId",
                table: "Fanlar",
                column: "GuruhId");

            migrationBuilder.CreateIndex(
                name: "IX_Fanlar_OqituvchiId",
                table: "Fanlar",
                column: "OqituvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_Guruhlar_YonalishId",
                table: "Guruhlar",
                column: "YonalishId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoriyaIshlari_FanId",
                table: "LaboratoriyaIshlari",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoriyaIshlari_OqituvchiId",
                table: "LaboratoriyaIshlari",
                column: "OqituvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoriyaJavoblari_LaboratoriyaIshiId",
                table: "LaboratoriyaJavoblari",
                column: "LaboratoriyaIshiId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoriyaJavoblari_TalabaId",
                table: "LaboratoriyaJavoblari",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_OnlineDarslar_FanId",
                table: "OnlineDarslar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_OnlineDarslar_OqituvchiId",
                table: "OnlineDarslar",
                column: "OqituvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_TestJavoblar_SavolId",
                table: "TestJavoblar",
                column: "SavolId");

            migrationBuilder.CreateIndex(
                name: "IX_Testlar_FanId",
                table: "Testlar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_TestNatijalari_TalabaId",
                table: "TestNatijalari",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_TestNatijalari_TestId",
                table: "TestNatijalari",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestSavollar_TestId",
                table: "TestSavollar",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TopshiriqJavoblari_TalabaId",
                table: "TopshiriqJavoblari",
                column: "TalabaId");

            migrationBuilder.CreateIndex(
                name: "IX_TopshiriqJavoblari_TopshiriqId",
                table: "TopshiriqJavoblari",
                column: "TopshiriqId");

            migrationBuilder.CreateIndex(
                name: "IX_Topshiriqlar_FanId",
                table: "Topshiriqlar",
                column: "FanId");

            migrationBuilder.CreateIndex(
                name: "IX_Topshiriqlar_OqituvchiId",
                table: "Topshiriqlar",
                column: "OqituvchiId");

            migrationBuilder.CreateIndex(
                name: "IX_Yonalishlar_FakultetId",
                table: "Yonalishlar",
                column: "FakultetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AloqaXabarlari");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AuditLoglari");

            migrationBuilder.DropTable(
                name: "Baholar");

            migrationBuilder.DropTable(
                name: "ChatXabarlari");

            migrationBuilder.DropTable(
                name: "DarsJadvallari");

            migrationBuilder.DropTable(
                name: "DarsMateriallari");

            migrationBuilder.DropTable(
                name: "Davomatlar");

            migrationBuilder.DropTable(
                name: "Elonlar");

            migrationBuilder.DropTable(
                name: "FaceIdLoglari");

            migrationBuilder.DropTable(
                name: "LaboratoriyaJavoblari");

            migrationBuilder.DropTable(
                name: "OnlineDarslar");

            migrationBuilder.DropTable(
                name: "TestJavoblar");

            migrationBuilder.DropTable(
                name: "TestNatijalari");

            migrationBuilder.DropTable(
                name: "TizimSozlamalari");

            migrationBuilder.DropTable(
                name: "TopshiriqJavoblari");

            migrationBuilder.DropTable(
                name: "Yangiliklar");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "LaboratoriyaIshlari");

            migrationBuilder.DropTable(
                name: "TestSavollar");

            migrationBuilder.DropTable(
                name: "Topshiriqlar");

            migrationBuilder.DropTable(
                name: "Testlar");

            migrationBuilder.DropTable(
                name: "Fanlar");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Guruhlar");

            migrationBuilder.DropTable(
                name: "Yonalishlar");

            migrationBuilder.DropTable(
                name: "Fakultetlar");
        }
    }
}
