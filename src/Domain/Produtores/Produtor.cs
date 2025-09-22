using System;
using Domain.Catalogos;
using Domain.Ofertas;
using Domain.Pagamentos;
using FluentResults;

namespace Domain.Produtores
{
    public class Produtor
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string IBAN { get; private set; }
        public string NumeroTelefone { get; private set; }
        public Catalogo Catalogo { get; private set; } = new Catalogo();
        public List<Pagamento> Pagamentos { get; set; }
        public Guid AmapId { get; set; }
        private Produtor() { }

        public Produtor(string nome, string email, string iban, string numeroTelefone)
        {
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            IBAN = iban ?? throw new ArgumentNullException(nameof(iban));
            NumeroTelefone = numeroTelefone ?? throw new ArgumentNullException(nameof(numeroTelefone));
        }

        public Result AtualizarInformacoes(string? nome, string? email, string? iban, string? numeroTelefone)
        {
            Nome = string.IsNullOrWhiteSpace(nome) ? Nome : nome;
            Email = string.IsNullOrWhiteSpace(email) ? Email : email;
            IBAN = string.IsNullOrWhiteSpace(iban) ? IBAN : iban;
            NumeroTelefone = string.IsNullOrWhiteSpace(numeroTelefone) ? NumeroTelefone : numeroTelefone;

            return Result.Ok();
        }

        public void CreateOferta(Oferta ofertaTeste)
        {
            //Ofertas.Add(oferta);
        }
    }
}
