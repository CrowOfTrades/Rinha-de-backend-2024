namespace Domain.Responses
{
    public class AddTransactionResponse
    {
        /// <summary>
        /// deve ser o limite cadastrado do cliente.
        /// </summary>
        public int Limite { get; set; }
        /// <summary>
        /// deve ser o novo saldo após a conclusão da transação.
        /// </summary>
        public int Saldo { get; set; }
    }
}
