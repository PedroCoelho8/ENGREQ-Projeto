using FluentResults;

namespace Domain.Subscricoes.Errors;

    public class PeriodoSubscricaoErrors
    {
        public const string PeriodoSubscricaoNaoExisteErrorCode = " PeriodoSubscricao.NãoExiste";
        public const string PeriodoSubscricaoNaoExisteErrorMessage = "O  PeriodoSubscricao não existe.";

        public static readonly Error  PeriodoSubscricaoNaoExiste =
            new Error(PeriodoSubscricaoNaoExisteErrorCode).WithMetadata("Message", PeriodoSubscricaoNaoExisteErrorMessage);
    }