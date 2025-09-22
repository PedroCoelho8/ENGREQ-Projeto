using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;

namespace Domain.Produtores.Constants.Errors
{
    public class ProdutorErrors
    {
        public const string ProdutorNaoExisteErrorCode = "Produtor.NãoExiste";
        public const string ProdutorNaoExisteErrorMessage = "O produtor não existe.";

        public static readonly Error ProdutorNaoExiste =
            new Error(ProdutorNaoExisteErrorCode).WithMetadata("Message", ProdutorNaoExisteErrorMessage);
    }
}