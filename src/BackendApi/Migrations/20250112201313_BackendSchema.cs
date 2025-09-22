using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendApi.Migrations
{
    /// <inheritdoc />
    public partial class BackendSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Amaps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amaps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Catalogos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Coprodutores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IBAN = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: false),
                    NumeroTelefone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coprodutores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gestores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "text", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gestores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionPeriod",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DeliveryDates = table.Column<List<DateOnly>>(type: "date[]", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPeriod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cabazes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Preco = table.Column<decimal>(type: "numeric", nullable: false),
                    UnidadeMedida = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Fotografia = table.Column<byte[]>(type: "bytea", nullable: true),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false),
                    CatalogoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cabazes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cabazes_Catalogos_CatalogoId",
                        column: x => x.CatalogoId,
                        principalTable: "Catalogos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Produtores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IBAN = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: false),
                    NumeroTelefone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    CatalogoId = table.Column<Guid>(type: "uuid", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produtores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produtores_Catalogos_CatalogoId",
                        column: x => x.CatalogoId,
                        principalTable: "Catalogos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Produtos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Fotografia = table.Column<byte[]>(type: "bytea", nullable: true),
                    Preco = table.Column<decimal>(type: "numeric", nullable: false),
                    UnidadeMedida = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false),
                    CatalogoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produtos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produtos_Catalogos_CatalogoId",
                        column: x => x.CatalogoId,
                        principalTable: "Catalogos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContaCorrente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CoprodutorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Saldo = table.Column<double>(type: "double precision", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContaCorrente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContaCorrente_Coprodutores_CoprodutorId",
                        column: x => x.CoprodutorId,
                        principalTable: "Coprodutores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscricoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdCoprodutor = table.Column<Guid>(type: "uuid", nullable: false),
                    IdOferta = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscriptionPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    EstadoSubscricao = table.Column<int>(type: "integer", nullable: false),
                    FormaPagamento = table.Column<int>(type: "integer", nullable: false),
                    FormaFracionamento = table.Column<int>(type: "integer", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscricoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscricoes_Coprodutores_IdCoprodutor",
                        column: x => x.IdCoprodutor,
                        principalTable: "Coprodutores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notificacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubscriptionPeriodId = table.Column<Guid>(type: "uuid", nullable: true),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notificacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notificacoes_SubscriptionPeriod_SubscriptionPeriodId",
                        column: x => x.SubscriptionPeriodId,
                        principalTable: "SubscriptionPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ofertas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProdutorId = table.Column<Guid>(type: "uuid", nullable: false),
                    FormasPagamento = table.Column<int[]>(type: "integer[]", nullable: false),
                    FormasFracionamento = table.Column<int[]>(type: "integer[]", nullable: false),
                    PeriodoSubscricaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoOferta = table.Column<int>(type: "integer", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ofertas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ofertas_Produtores_ProdutorId",
                        column: x => x.ProdutorId,
                        principalTable: "Produtores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ofertas_SubscriptionPeriod_PeriodoSubscricaoId",
                        column: x => x.PeriodoSubscricaoId,
                        principalTable: "SubscriptionPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CabazProduto",
                columns: table => new
                {
                    CabazId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProdutosId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CabazProduto", x => new { x.CabazId, x.ProdutosId });
                    table.ForeignKey(
                        name: "FK_CabazProduto_Cabazes_CabazId",
                        column: x => x.CabazId,
                        principalTable: "Cabazes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CabazProduto_Produtos_ProdutosId",
                        column: x => x.ProdutosId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Entregas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscricaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataEntrega = table.Column<DateOnly>(type: "date", nullable: false),
                    EstadoEntrega = table.Column<int>(type: "integer", nullable: false),
                    AmapId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entregas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Entregas_Subscricoes_SubscricaoId",
                        column: x => x.SubscricaoId,
                        principalTable: "Subscricoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pagamentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscricaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataPagamento = table.Column<DateOnly>(type: "date", nullable: false),
                    RemetenteId = table.Column<Guid>(type: "uuid", nullable: false),
                    RemetenteIban = table.Column<string>(type: "text", nullable: false),
                    DestinatarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    DestinatarioIban = table.Column<string>(type: "text", nullable: false),
                    Quantia = table.Column<double>(type: "double precision", nullable: false),
                    EstadoPagamento = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagamentos_Coprodutores_RemetenteId",
                        column: x => x.RemetenteId,
                        principalTable: "Coprodutores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pagamentos_Produtores_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "Produtores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pagamentos_Subscricoes_SubscricaoId",
                        column: x => x.SubscricaoId,
                        principalTable: "Subscricoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cabazesoferta",
                columns: table => new
                {
                    OfertaId = table.Column<Guid>(type: "uuid", nullable: false),
                    CabazId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataEntrega = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cabazesoferta", x => new { x.OfertaId, x.CabazId, x.DataEntrega });
                    table.ForeignKey(
                        name: "FK_Cabazesoferta_Cabazes_CabazId",
                        column: x => x.CabazId,
                        principalTable: "Cabazes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cabazesoferta_Ofertas_OfertaId",
                        column: x => x.OfertaId,
                        principalTable: "Ofertas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProdutosOferta",
                columns: table => new
                {
                    OfertaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProdutoId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataEntrega = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutosOferta", x => new { x.OfertaId, x.ProdutoId, x.DataEntrega });
                    table.ForeignKey(
                        name: "FK_ProdutosOferta_Ofertas_OfertaId",
                        column: x => x.OfertaId,
                        principalTable: "Ofertas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProdutosOferta_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubscricaoProdutos",
                columns: table => new
                {
                    EntregaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProdutoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscricaoProdutos", x => new { x.EntregaId, x.ProdutoId });
                    table.ForeignKey(
                        name: "FK_SubscricaoProdutos_Entregas_EntregaId",
                        column: x => x.EntregaId,
                        principalTable: "Entregas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubscricaoProdutos_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cabazes_CatalogoId",
                table: "Cabazes",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cabazesoferta_CabazId",
                table: "Cabazesoferta",
                column: "CabazId");

            migrationBuilder.CreateIndex(
                name: "IX_CabazProduto_ProdutosId",
                table: "CabazProduto",
                column: "ProdutosId");

            migrationBuilder.CreateIndex(
                name: "IX_ContaCorrente_CoprodutorId",
                table: "ContaCorrente",
                column: "CoprodutorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_SubscricaoId",
                table: "Entregas",
                column: "SubscricaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Notificacoes_SubscriptionPeriodId",
                table: "Notificacoes",
                column: "SubscriptionPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Ofertas_PeriodoSubscricaoId",
                table: "Ofertas",
                column: "PeriodoSubscricaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Ofertas_ProdutorId",
                table: "Ofertas",
                column: "ProdutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_DestinatarioId",
                table: "Pagamentos",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_RemetenteId",
                table: "Pagamentos",
                column: "RemetenteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_SubscricaoId",
                table: "Pagamentos",
                column: "SubscricaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Produtores_CatalogoId",
                table: "Produtores",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_Produtos_CatalogoId",
                table: "Produtos",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutosOferta_ProdutoId",
                table: "ProdutosOferta",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscricaoProdutos_ProdutoId",
                table: "SubscricaoProdutos",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscricoes_IdCoprodutor",
                table: "Subscricoes",
                column: "IdCoprodutor");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Amaps");

            migrationBuilder.DropTable(
                name: "Cabazesoferta");

            migrationBuilder.DropTable(
                name: "CabazProduto");

            migrationBuilder.DropTable(
                name: "ContaCorrente");

            migrationBuilder.DropTable(
                name: "Gestores");

            migrationBuilder.DropTable(
                name: "Notificacoes");

            migrationBuilder.DropTable(
                name: "Pagamentos");

            migrationBuilder.DropTable(
                name: "ProdutosOferta");

            migrationBuilder.DropTable(
                name: "SubscricaoProdutos");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Cabazes");

            migrationBuilder.DropTable(
                name: "Ofertas");

            migrationBuilder.DropTable(
                name: "Entregas");

            migrationBuilder.DropTable(
                name: "Produtos");

            migrationBuilder.DropTable(
                name: "Produtores");

            migrationBuilder.DropTable(
                name: "SubscriptionPeriod");

            migrationBuilder.DropTable(
                name: "Subscricoes");

            migrationBuilder.DropTable(
                name: "Catalogos");

            migrationBuilder.DropTable(
                name: "Coprodutores");
        }
    }
}
