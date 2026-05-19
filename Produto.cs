using System;

public class Produto
{
    public string Nome { get; private set; }
    public decimal Preco { get; private set; }
    public int Quantidade { get; private set; }

    public Produto(string nome, decimal preco, int quantidade = 0)
    {
        AlterarNome(nome);
        AlterarPreco(preco);
        if (quantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa.");
        Quantidade = quantidade;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome não pode ser vazio.");
        Nome = nome.Trim();
    }

    public void AlterarPreco(decimal preco)
    {
        if (preco <= 0) throw new ArgumentException("Preço deve ser maior que zero.");
        Preco = preco;
    }

    public decimal CalcularValorEstoque()
    {
        return Preco * Quantidade;
    }

    public void Repor(int quantidade)
    {
        if (quantidade <= 0) throw new ArgumentException("Quantidade de reposição deve ser positiva.");
        Quantidade += quantidade;
    }

    public void Baixar(int quantidade)
    {
        if (quantidade <= 0) throw new ArgumentException("Quantidade a baixar deve ser positiva.");
        if (quantidade > Quantidade) throw new InvalidOperationException("Estoque insuficiente.");
        Quantidade -= quantidade;
    }
}