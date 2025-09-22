using System;
using System.Linq;
using Domain.Produtos;
using Domain.Produtos.Errors;
using FluentAssertions;
using Moq;
using Xunit;

namespace Domain.Tests
{
    public class CabazTests
    {
        [Fact]
        public void Create_QuandoNomeInvalido_DeveFalhar()
        {
            // Arrange
            var nomeInvalido = "";
            var descricaoValida = "Descrição Cabaz";
            var precoValido = 10m;
            var unidadeValida = "kg";

            // Act
            var resultado = Cabaz.Create(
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
            var nomeValido = "Cabaz Teste";
            var descricaoInvalida = "";
            var precoValido = 10m;
            var unidadeValida = "kg";

            // Act
            var resultado = Cabaz.Create(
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
            var nomeValido = "Cabaz Teste";
            var descricaoValida = "Desc Cabaz";
            var precoInvalido = -5m;
            var unidadeValida = "un";

            // Act
            var resultado = Cabaz.Create(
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
            var nomeValido = "Cabaz Teste";
            var descricaoValida = "Desc Cabaz";
            var precoValido = 15m;
            var unidadeInvalida = "";

            // Act
            var resultado = Cabaz.Create(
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
        public void Create_QuandoParametrosValidos_DeveRetornarSucesso()
        {
            // Arrange
            var nomeValido = "Cabaz de Frutas";
            var descricaoValida = "Inclui maçã, banana, etc.";
            var precoValido = 20m;
            var unidadeValida = "un";
            byte[]? fotoNula = null;

            // Act
            var resultado = Cabaz.Create(
                nomeValido,
                descricaoValida,
                precoValido,
                unidadeValida,
                fotoNula
            );

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            var cabaz = resultado.Value;
            cabaz.Nome.Should().Be(nomeValido);
            cabaz.Descricao.Should().Be(descricaoValida);
            cabaz.Preco.Should().Be(precoValido);
            cabaz.UnidadeMedida.Should().Be(unidadeValida);
            cabaz.Produtos.Should().BeEmpty();
            cabaz.Fotografia.Should().BeNull();
        }

        [Fact]
        public void AdicionarProduto_QuandoProdutoValido_DeveRetornarSucesso()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz A", "Desc A", 10m, "un").Value;

            var mockProduto = new Mock<Produto>();
			
            mockProduto.SetupGet(p => p.Nome).Returns("Banana");
            mockProduto.SetupGet(p => p.Descricao).Returns("Banana doce");
            mockProduto.SetupGet(p => p.Id).Returns(Guid.NewGuid());

            // Act
            var resultado = cabaz.AdicionarProduto(mockProduto.Object);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            cabaz.Produtos.Should().Contain(mockProduto.Object);
        }

        [Fact]
        public void AdicionarProduto_QuandoProdutoDuplicado_DeveFalhar()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz B", "Desc B", 10m, "un").Value;

            var mockProdutoOriginal = new Mock<Produto>();
            mockProdutoOriginal.SetupGet(p => p.Nome).Returns("Maçã");
            mockProdutoOriginal.SetupGet(p => p.Descricao).Returns("Maçã vermelha");

            var mockProdutoDuplicado = new Mock<Produto>();
            mockProdutoDuplicado.SetupGet(p => p.Nome).Returns("maçã");
            mockProdutoDuplicado.SetupGet(p => p.Descricao).Returns("maçã vermelha");

            cabaz.AdicionarProduto(mockProdutoOriginal.Object);

            // Act
            var resultado = cabaz.AdicionarProduto(mockProdutoDuplicado.Object);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e.Message == "Já existe esse produto no cabaz.");
        }

        [Fact]
        public void RemoverProduto_QuandoExiste_DeveRetornarSucesso()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz C", "Desc C", 15m, "kg").Value;

            var mockProduto = new Mock<Produto>();
            var idProduto = Guid.NewGuid();
            mockProduto.SetupGet(p => p.Id).Returns(idProduto);
            mockProduto.SetupGet(p => p.Nome).Returns("Alface");

            cabaz.AdicionarProduto(mockProduto.Object);

            // Act
            var resultado = cabaz.RemoverProduto(idProduto);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            cabaz.Produtos.Should().NotContain(mockProduto.Object);
        }

        [Fact]
        public void RemoverProduto_QuandoNaoExiste_DeveFalhar()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz D", "Desc D", 5m, "un").Value;
            var produtoIdInexistente = Guid.NewGuid();

            // Act
            var resultado = cabaz.RemoverProduto(produtoIdInexistente);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e.Message == "O produto não pode ser removido porque não pertence a um cabaz");
        }

        [Fact]
        public void Atualizar_QuandoValido_DeveRetornarSucesso()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz X", "Desc X", 10m, "un").Value;

            // Act
            var resultUpdate = cabaz.Atualizar(
                nome: "Cabaz Atualizado",
                descricao: "Nova descrição",
                preco: 12m,
                unidadeMedida: "kg",
                fotografia: new byte[] { 1, 2, 3 }
            );

            // Assert
            resultUpdate.IsSuccess.Should().BeTrue();
            cabaz.Nome.Should().Be("Cabaz Atualizado");
            cabaz.Descricao.Should().Be("Nova descrição");
            cabaz.Preco.Should().Be(12m);
            cabaz.UnidadeMedida.Should().Be("kg");
            cabaz.Fotografia.Should().BeEquivalentTo(new byte[] { 1, 2, 3 });
        }

        [Fact]
        public void Atualizar_QuandoPrecoNegativo_DeveFalhar()
        {
            // Arrange
            var cabaz = Cabaz.Create("Cabaz Y", "Desc Y", 10m, "un").Value;

            // Act
            var resultUpdate = cabaz.Atualizar(
                preco: -3m
            );

            // Assert
            resultUpdate.IsFailed.Should().BeTrue();
            resultUpdate.Errors.Should().ContainSingle(e => e == ProdutosErrors.PrecoProdutoObrigatorio);
        }
    }
}
