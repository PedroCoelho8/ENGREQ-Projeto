using System;
using Domain.Produtos;
using Domain.Produtos.Errors;
using FluentAssertions;
using Xunit;

namespace Domain.Tests
{
    public class ProdutoTests
    {
        [Fact]
        public void Create_QuandoNomeInvalido_DeveFalhar()
        {
            // Arrange
            var nomeInvalido = "";
            var descricaoValida = "Descrição válida";
            var precoValido = 10m;
            var unidadeValida = "kg";

            // Act
            var resultado = Produto.Create(
                nomeInvalido,
                descricaoValida,
                precoValido,
                unidadeValida
            );

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == ProdutosErrors.NomeProdutoObrigatorio);
        }

        [Fact]
        public void Create_QuandoDescricaoInvalida_DeveFalhar()
        {
            // Arrange
            var nomeValido = "Produto Teste";
            var descricaoInvalida = "";
            var precoValido = 5m;
            var unidadeValida = "un";

            // Act
            var resultado = Produto.Create(
                nomeValido,
                descricaoInvalida,
                precoValido,
                unidadeValida
            );

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == ProdutosErrors.DescricaoProdutoObrigatoria);
        }

        [Fact]
        public void Create_QuandoPrecoNegativo_DeveFalhar()
        {
            // Arrange
            var nomeValido = "Produto Teste";
            var descricaoValida = "Alguma Descrição";
            var precoInvalido = -10m;
            var unidadeValida = "kg";

            // Act
            var resultado = Produto.Create(
                nomeValido,
                descricaoValida,
                precoInvalido,
                unidadeValida
            );

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == ProdutosErrors.PrecoProdutoObrigatorio);
        }

        [Fact]
        public void Create_QuandoUnidadeMedidaInvalida_DeveFalhar()
        {
            // Arrange
            var nomeValido = "Produto Teste";
            var descricaoValida = "Alguma Descrição";
            var precoValido = 10m;
            var unidadeInvalida = "";

            // Act
            var resultado = Produto.Create(
                nomeValido,
                descricaoValida,
                precoValido,
                unidadeInvalida
            );

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == ProdutosErrors.UnidadeMedidaProdutoObrigatoria);
        }

        [Fact]
        public void Create_QuandoFotografiaNaoNulaMasVazia_DeveFalhar()
        {
            // Arrange
            var nomeValido = "Produto Teste";
            var descricaoValida = "Alguma Descrição";
            var precoValido = 5m;
            var unidadeValida = "un";
            var fotografiaVazia = new byte[0];

            // Act
            var resultado = Produto.Create(
                nomeValido,
                descricaoValida,
                precoValido,
                unidadeValida,
                fotografiaVazia
            );

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == ProdutosErrors.FotografiaObrigatoria);
        }

        [Fact]
        public void Create_QuandoParametrosValidos_DeveRetornarSucesso()
        {
            // Arrange
            var nomeValido = "Produto Teste";
            var descricaoValida = "Alguma Descrição";
            var precoValido = 5m;
            var unidadeValida = "un";
            byte[]? fotoNula = null;

            // Act
            var resultado = Produto.Create(
                nomeValido,
                descricaoValida,
                precoValido,
                unidadeValida,
                fotoNula
            );

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            var produto = resultado.Value;
            produto.Nome.Should().Be(nomeValido);
            produto.Descricao.Should().Be(descricaoValida);
            produto.Preco.Should().Be(precoValido);
            produto.UnidadeMedida.Should().Be(unidadeValida);
            produto.Fotografia.Should().BeNull();
        }

        [Fact]
        public void Atualizar_QuandoDadosValidos_DeveRetornarSucesso()
        {
            // Arrange
            var produto = Produto.Create("Pão", "Pão de trigo", 2m, "un").Value;

            // Act
            var atualizacao = produto.Atualizar(
                nome: "Pão Integral",
                descricao: "Pão com farinha integral",
                preco: 2.5m,
                unidadeMedida: "unidade",
                fotografia: new byte[] { 1, 2, 3 }
            );

            // Assert
            atualizacao.IsSuccess.Should().BeTrue();
            produto.Nome.Should().Be("Pão Integral");
            produto.Descricao.Should().Be("Pão com farinha integral");
            produto.Preco.Should().Be(2.5m);
            produto.UnidadeMedida.Should().Be("unidade");
            produto.Fotografia.Should().BeEquivalentTo(new byte[] { 1, 2, 3 });
        }

        [Fact]
        public void Atualizar_QuandoPrecoNegativo_DeveFalhar()
        {
            // Arrange
            var produto = Produto.Create("Café", "Café moído", 10m, "kg").Value;

            // Act
            var atualizacao = produto.Atualizar(
                preco: -5m  // valor inválido
            );

            // Assert
            atualizacao.IsFailed.Should().BeTrue();
            atualizacao.Errors.Should().ContainSingle(e => e == ProdutosErrors.PrecoProdutoObrigatorio);
        }
    }
}
