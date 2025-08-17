using Domain.Enum;
using System;
using System.Collections.Generic;

namespace Domain.Responses
{
    public class ExtractResponse
    {
        public ExtractBalance Saldo { get; set; }
        /// <summary>
        /// é uma lista ordenada por data/hora das transações de forma decrescente contendo até as 10 últimas transações com o seguinte:
        /// </summary>
        public List<Transaction> UltimasTransacoes { get; set; }
    }

    public class ExtractBalance
    {
        /// <summary>
        /// deve ser o saldo total atual do cliente (não apenas das últimas transações seguintes exibidas).
        /// </summary>
        public int Total { get; set; }
        /// <summary>
        /// deve ser a data/hora da consulta do extrato.
        /// </summary>
        public DateTimeOffset DataExtrato { get; set; }
        /// <summary>
        /// deve ser o limite cadastrado do cliente.
        /// </summary>
        public int Limite { get; set; }
    }

    public class Transaction
    {
        /// <summary>
        /// deve ser o valor da transação.
        /// </summary>
        public int Valor { get; set; }
        /// <summary>
        /// deve ser c para crédito e d para débito.
        /// </summary>
        public ETransactionType Tipo { get; set; }
        /// <summary>
        /// deve ser a descrição informada durante a transação.
        /// </summary>
        public string Descricao { get; set; }
        /// <summary>
        /// deve ser a data/hora da realização da transação.
        /// </summary>
        public DateTimeOffset RealizadaEm { get; set; }
    }
}
