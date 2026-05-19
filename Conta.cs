using System;

public class Conta
{
    public string Titular { get; private set; }
    public decimal Saldo { get; private set; }

    public Conta(string titular, decimal saldoInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(titular)) throw new ArgumentException("Titular não pode ser vazio.");
        if (saldoInicial < 0) throw new ArgumentException("Saldo inicial não pode ser negativo.");
        Titular = titular.Trim();
        Saldo = saldoInicial;
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0) throw new ArgumentException("Depósito deve ser positivo.");
        Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if (valor <= 0) throw new ArgumentException("Saque deve ser positivo.");
        if (valor > Saldo) throw new InvalidOperationException("Saldo insuficiente.");
        Saldo -= valor;
    }
}