using Domain.Produtores;
using Domain.Pagamentos;
using FluentAssertions;
using Moq;

namespace Domain.Tests
{
    public class ProdutorTests
    {
        [Fact]
        public void Construtor_QuandoNomeNulo_DeveLancarArgumentNullException()
        {
            // Arrange
            string? nomeNulo = null;
            var emailValido = "produtor@email";
            var ibanValido = "PT50 1234 1234 1234 1234";
            var telefoneValido = "912345678";

            // Act
            Action act = () =>
            {
                var _ = new Produtor(nomeNulo!, emailValido, ibanValido, telefoneValido);
            };

            // Assert
            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("nome");
        }

        [Fact]
        public void Construtor_QuandoArgumentosValidos_DeveCriarProdutor()
        {
            // Arrange
            var nomeValido = "Produtor X";
            var emailValido = "produtor@teste.com";
            var ibanValido = "PT50 0000 0000 0000 0000";
            var telefoneValido = "930000000";

            // Act
            var produtor = new Produtor(nomeValido, emailValido, ibanValido, telefoneValido);

            // Assert
            produtor.Nome.Should().Be(nomeValido);
            produtor.Email.Should().Be(emailValido);
            produtor.IBAN.Should().Be(ibanValido);
            produtor.NumeroTelefone.Should().Be(telefoneValido);
            produtor.Catalogo.Should().NotBeNull();
            produtor.Pagamentos.Should().BeNull();
        }

        [Fact]
        public void AtualizarInformacoes_QuandoValoresValidos_DeveAtualizar()
        {
            // Arrange
            var produtor = new Produtor("Produtor", "email@teste", "PT50", "910000000");
            var novoNome = "Produtor Atualizado";
            var novoEmail = "novo@teste";
            var novoIban = "PT50 1111 2222 3333";
            var novoTelefone = "929999999";

            // Act
            var resultado = produtor.AtualizarInformacoes(
                nome: novoNome,
                email: novoEmail,
                iban: novoIban,
                numeroTelefone: novoTelefone
            );

            // Assert
            resultado.IsSuccess.Should().BeTrue();
            produtor.Nome.Should().Be(novoNome);
            produtor.Email.Should().Be(novoEmail);
            produtor.IBAN.Should().Be(novoIban);
            produtor.NumeroTelefone.Should().Be(novoTelefone);
        }


        [Fact]
        public void Pagamentos_QuandoAdicionamosMockDePagamento_DeveSerArmazenado()
        {
            // Arrange
            var produtor = new Produtor("Produtor", "mail@mail.com", "PT50 1234", "910000000");
            produtor.Pagamentos = new List<Pagamento>();

            var mockPagamento = new Mock<Pagamento>();
            mockPagamento.SetupGet(p => p.Id).Returns(Guid.NewGuid());
            mockPagamento.SetupGet(p => p.Quantia).Returns(50.0);

            // Act
            produtor.Pagamentos.Add(mockPagamento.Object);

            // Assert
            produtor.Pagamentos.Should().ContainSingle(p => p == mockPagamento.Object);
        }

        [Fact]
        public void Pagamentos_QuandoListaVazia_DeveSerPossivelSubstituirPorListaMock()
        {
            // Arrange
            var produtor = new Produtor("Produtor", "mail@mail.com", "PT50 1234", "910000000");
            var mockListaPagamentos = new Mock<List<Pagamento>>();

			//Act
            produtor.Pagamentos = mockListaPagamentos.Object;

            // Assert
            produtor.Pagamentos.Should().NotBeNull();
        }
    }
}
