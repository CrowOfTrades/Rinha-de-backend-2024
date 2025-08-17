using Domain.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Mappers
{
    public static class TransactionMappers
    {
        public static AddTransactionResponse MapToTResponse(this IList<Transaction> transactions, out int limitUsage, out int creditUsage)
        {
            limitUsage = transactions.Where(w => w.Tipo == Enum.ETransactionType.d).Sum(s => s.Valor);
            creditUsage = transactions.Where(w => w.Tipo == Enum.ETransactionType.c).Sum(s => s.Valor);

            return new AddTransactionResponse()
            {
                Limite = limitUsage,
                Saldo = creditUsage,
            };
        }
    }
}
