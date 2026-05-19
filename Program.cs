using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TESTES DE ENCAPSULAMENTO ===\n");

        Console.WriteLine("PARTE 1 - Diagnóstico");
        Console.WriteLine("1) Campos públicos expõem dados internos.");
        Console.WriteLine("2) Não há validação para nome vazio ou preço negativo.");
        Console.WriteLine("3) O objeto pode ficar em estado inconsistente.\n");
        Console.WriteLine("Exemplo de erro lógico: produto com preço negativo seria aceito na versão original.\n");

        Console.WriteLine("PARTE 2 - Produto");
        try
        {
            var produtoInvalido = new Produto("", -10m);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Produto inválido bloqueado: " + ex.Message);
        }

        var produto = new Produto("Caneta", 2.50m, 10);
        produto.Repor(5);
        Console.WriteLine($"Produto válido: {produto.Nome} | Preço: {produto.Preco} | Quantidade: {produto.Quantidade} | Valor estoque: {produto.CalcularValorEstoque()}");

        Console.WriteLine("\nPARTE 3 - Pessoa");
        try
        {
            var pessoaInvalida = new Pessoa("", 200);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Pessoa inválida bloqueada: " + ex.Message);
        }

        var pessoa = new Pessoa("João Vitor", 20);
        Console.WriteLine($"Pessoa válida: {pessoa.Nome} | Idade: {pessoa.Idade}");

        Console.WriteLine("\nPARTE 4 - Conta");
        var conta = new Conta("Maria", 100m);
        try
        {
            conta.Sacar(200m);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Saque bloqueado: " + ex.Message);
        }
        conta.Depositar(50m);
        conta.Sacar(20m);
        Console.WriteLine($"Conta válida: {conta.Titular} | Saldo: {conta.Saldo}");
        Console.WriteLine("Pergunta reflexiva: não existe set para o saldo porque ele só deve mudar por depósito e saque, mantendo as regras de negócio.\n");

        Console.WriteLine("PARTE 5 - Aluno");
        try
        {
            var alunoInvalido = new Aluno("", "", 5);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Aluno inválido bloqueado: " + ex.Message);
        }

        var aluno = new Aluno("Ana", "2026A001", 18);
        aluno.AdicionarNota(8.5m);
        aluno.AdicionarNota(7.0m);
        aluno.AdicionarNota(9.0m);
        Console.WriteLine($"Aluno válido: {aluno.Nome} | Matrícula: {aluno.Matricula} | Idade: {aluno.Idade} | Média: {aluno.CalcularMedia():0.00} | Aprovado: {aluno.EstaAprovado()}");

        Console.WriteLine("\nPARTE 6 - Reflexão Conceitual");
        Console.WriteLine("1) Atributos públicos permitem alterações sem controle e quebram a integridade do objeto.");
        Console.WriteLine("2) Campo é armazenamento direto; propriedade encapsula acesso e pode validar dados.");
        Console.WriteLine("3) Use método quando houver regra de negócio, validação ou efeito colateral.");
        Console.WriteLine("4) Estado válido significa que o objeto sempre respeita suas regras e invariantes.\n");

        Console.WriteLine("PARTE 7 - Testes simples concluídos com sucesso.");
    }
}