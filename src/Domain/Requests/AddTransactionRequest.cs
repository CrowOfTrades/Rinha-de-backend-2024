using Domain.Enum;

namespace Domain.Requests
{
    public class AddTransactionRequest
    {
        public string Id { get; set; }
        /// <summary>
        /// deve ser um número inteiro positivo que representa centavos (não vamos trabalhar com frações de centavos). Por exemplo, R$ 10 são 1000 centavos.
        /// </summary>
        public required int Valor { get; set; }
        /// <summary>
        /// deve ser apenas c para crédito ou d para débito.
        /// </summary>
        public required ETransactionType Tipo { get; set; }
        /// <summary>
        /// deve ser uma string de 1 a 10 caracteres.
        /// </summary>
        public required string Descricao { get; set; }
    }
}
