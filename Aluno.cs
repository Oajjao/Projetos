using System;
using System.Collections.Generic;
using System.Linq;

public class Aluno
{
    public string Nome { get; private set; }
    public string Matricula { get; private set; }
    public int Idade { get; private set; }
    private readonly List<decimal> notas = new List<decimal>();

    public Aluno(string nome, string matricula, int idade)
    {
        AlterarNome(nome);
        AlterarMatricula(matricula);
        AlterarIdade(idade);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome não pode ser vazio.");
        Nome = nome.Trim();
    }

    public void AlterarMatricula(string matricula)
    {
        if (string.IsNullOrWhiteSpace(matricula)) throw new ArgumentException("Matrícula não pode ser vazia.");
        Matricula = matricula.Trim();
    }

    public void AlterarIdade(int idade)
    {
        if (idade < 10 || idade > 100) throw new ArgumentException("Idade do aluno deve estar entre 10 e 100.");
        Idade = idade;
    }

    public void AdicionarNota(decimal nota)
    {
        if (nota < 0 || nota > 10) throw new ArgumentException("Nota deve estar entre 0 e 10.");
        notas.Add(nota);
    }

    public decimal CalcularMedia()
    {
        if (notas.Count == 0) return 0m;
        return notas.Average();
    }

    public bool EstaAprovado(decimal mediaMinima = 6m)
    {
        return CalcularMedia() >= mediaMinima;
    }
}