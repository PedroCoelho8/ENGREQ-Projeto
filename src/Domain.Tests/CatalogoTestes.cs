using System;
using Domain.Catalogos;
using Domain.Catalogos.Errors;
using Domain.Produtos;
using FluentAssertions;
using Moq;
using Xunit;

namespace Domain.Tests
{
    public class CatalogoTests
    {
        [Fact]
        public void AdicionarProduto_QuandoProdutoEValido_DeveRetornarSucesso()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockProduto = new Mock<Produto>();

            mockProduto.SetupGet(p => p.Nome).Returns("StubProduto");
            mockProduto.SetupGet(p => p.Descricao).Returns("Produto de teste");
            mockProduto.SetupGet(p => p.Preco).Returns(10m);
            mockProduto.SetupGet(p => p.UnidadeMedida).Returns("kg");

            var produtoMock = mockProduto.Object;

            // Act
            var resultado = catalogo.AdicionarProduto(produtoMock);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            resultado.Value.Should().Be(produtoMock);
            catalogo.Produtos.Should().Contain(produtoMock);
        }

        [Fact]
        public void AdicionarProduto_QuandoProdutoJaExiste_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockProdutoOriginal = new Mock<Produto>();
            mockProdutoOriginal.SetupGet(p => p.Nome).Returns("Maçã");
            mockProdutoOriginal.SetupGet(p => p.Descricao).Returns("Maçã vermelha");

            var mockProdutoDuplicado = new Mock<Produto>();
            mockProdutoDuplicado.SetupGet(p => p.Nome).Returns("maçã");
            mockProdutoDuplicado.SetupGet(p => p.Descricao).Returns("maçã vermelha");

            catalogo.AdicionarProduto(mockProdutoOriginal.Object);

            // Act
            var resultado = catalogo.AdicionarProduto(mockProdutoDuplicado.Object);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e.Message == CatalogoErrors.ProdutoDuplicado.Message);
        }

        [Fact]
        public void RemoverProduto_QuandoNaoEstaEmCabaz_DeveRetornarSucesso()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockProduto = new Mock<Produto>();
            mockProduto.SetupGet(p => p.Id).Returns(Guid.NewGuid());
            mockProduto.SetupGet(p => p.Nome).Returns("Banana Stub");
            mockProduto.SetupGet(p => p.Descricao).Returns("Banana de teste");
            mockProduto.SetupGet(p => p.Preco).Returns(1m);
            mockProduto.SetupGet(p => p.UnidadeMedida).Returns("kg");

            var produto = mockProduto.Object;
            catalogo.AdicionarProduto(produto);

            // Act
            var resultado = catalogo.RemoverProduto(produto.Id);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            catalogo.Produtos.Should().NotContain(produto);
        }

        [Fact]
        public void RemoverProduto_QuandoProdutoNaoExiste_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();
            var produtoIdInexistente = Guid.NewGuid();

            // Act
            var resultado = catalogo.RemoverProduto(produtoIdInexistente);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == CatalogoErrors.ProdutoNaoEncontrado);
        }

        [Fact]
        public void RemoverProduto_QuandoProdutoEstaAssociadoCabaz_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockProduto = new Mock<Produto>();
            var produtoId = Guid.NewGuid();
            mockProduto.SetupGet(p => p.Id).Returns(produtoId);
            mockProduto.SetupGet(p => p.Nome).Returns("Manga");
            mockProduto.SetupGet(p => p.Descricao).Returns("Manga doce");
            var produtoStub = mockProduto.Object;

            catalogo.AdicionarProduto(produtoStub);

            var mockCabaz = new Mock<Cabaz>();
            mockCabaz.SetupGet(c => c.Nome).Returns("Cabaz Frutas");
            mockCabaz.SetupGet(c => c.Descricao).Returns("Contém várias frutas");
            mockCabaz.SetupGet(c => c.Produtos).Returns(new List<Produto> { produtoStub });

            catalogo.AdicionarCabaz(mockCabaz.Object);

            // Act
            var resultado = catalogo.RemoverProduto(produtoId);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == CatalogoErrors.ProdutoAssociadoCabaz);
        }

        [Fact]
        public void AdicionarCabaz_QuandoCabazValido_DeveRetornarSucesso()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockCabaz = new Mock<Cabaz>();
            mockCabaz.SetupGet(c => c.Id).Returns(Guid.NewGuid());
            mockCabaz.SetupGet(c => c.Nome).Returns("Cabaz Vegetais");
            mockCabaz.SetupGet(c => c.Descricao).Returns("Alface, cenoura, etc.");
            mockCabaz.SetupGet(c => c.Preco).Returns(15m);
            mockCabaz.SetupGet(c => c.UnidadeMedida).Returns("un");

            var cabazStub = mockCabaz.Object;

            // Act
            var resultado = catalogo.AdicionarCabaz(cabazStub);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            resultado.Value.Should().Be(cabazStub);
            catalogo.Cabazes.Should().Contain(cabazStub);
        }

        [Fact]
        public void AdicionarCabaz_QuandoCabazNulo_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();

            // Act
            var resultado = catalogo.AdicionarCabaz(null);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == CatalogoErrors.CabazInvalido);
        }

        [Fact]
        public void AdicionarCabaz_QuandoCabazDuplicado_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockCabazOriginal = new Mock<Cabaz>();
            mockCabazOriginal.SetupGet(c => c.Nome).Returns("Cabaz X");
            mockCabazOriginal.SetupGet(c => c.Descricao).Returns("Descrição X");

            var mockCabazDuplicado = new Mock<Cabaz>();
            mockCabazDuplicado.SetupGet(c => c.Nome).Returns("cabaz x");
            mockCabazDuplicado.SetupGet(c => c.Descricao).Returns("descrição x");

            catalogo.AdicionarCabaz(mockCabazOriginal.Object);

            // Act
            var resultado = catalogo.AdicionarCabaz(mockCabazDuplicado.Object);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == CatalogoErrors.CabazDuplicado);
        }

        [Fact]
        public void RemoverCabaz_QuandoExiste_DeveRetornarSucesso()
        {
            // Arrange
            var catalogo = new Catalogo();

            var mockCabaz = new Mock<Cabaz>();
            var cabazId = Guid.NewGuid();
            mockCabaz.SetupGet(c => c.Id).Returns(cabazId);
            mockCabaz.SetupGet(c => c.Nome).Returns("Cabaz Simples");
            mockCabaz.SetupGet(c => c.Descricao).Returns("Mix básico");
            mockCabaz.SetupGet(c => c.Preco).Returns(3m);
            mockCabaz.SetupGet(c => c.UnidadeMedida).Returns("un");

            var cabazStub = mockCabaz.Object;
            catalogo.AdicionarCabaz(cabazStub);

            // Act
            var resultado = catalogo.RemoverCabaz(cabazId);

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            catalogo.Cabazes.Should().NotContain(cabazStub);
        }

        [Fact]
        public void RemoverCabaz_QuandoNaoExiste_DeveFalhar()
        {
            // Arrange
            var catalogo = new Catalogo();
            var cabazIdInexistente = Guid.NewGuid();

            // Act
            var resultado = catalogo.RemoverCabaz(cabazIdInexistente);

            // Assert
            resultado.IsFailed.Should().BeTrue();
            resultado.Errors.Should().ContainSingle(e => e == CatalogoErrors.CabazNaoEncontrado);
        }
    }
}
