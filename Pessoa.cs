using System;

public class Pessoa
{
    public string Nome { get; private set; }
    public int Idade { get; private set; }

    public Pessoa(string nome, int idade)
    {
        AlterarNome(nome);
        AlterarIdade(idade);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome não pode ser vazio.");
        Nome = nome.Trim();
    }

    public void AlterarIdade(int idade)
    {
        if (idade < 0 || idade > 120) throw new ArgumentException("Idade deve estar entre 0 e 120.");
        Idade = idade;
    }
}