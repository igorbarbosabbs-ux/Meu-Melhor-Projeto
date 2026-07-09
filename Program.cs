using System;
using System.Collections.Generic;

public class Aluno
{
    public int id {get; set; }
    public string nome {get; set; }
    public int idade {get;set; }
    public string curso {get; set; }
    public int nota {get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"id {id}");
        Console.WriteLine($"nome {nome}");
        Console.WriteLine($"idade {idade}");
        Console.WriteLine($"curso {curso}");
        Console.WriteLine($"nota {nota}");
        Console.WriteLine();
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite o id: ");
        int id = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite a idade: ");
        int idade = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o curso: ");
        string curso = Console.ReadLine();
        
        Console.WriteLine("Digite a nota: ");
        int nota = int.Parse(Console.ReadLine());

        Aluno aluno1 = new Aluno();
        aluno1.id = id;
        aluno1.nome = nome;
        aluno1.idade = idade;
        aluno1.curso = curso;
        aluno1.nota = nota;

        Console.WriteLine("Digite o id: ");
        int id2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o nome: ");
        string nome2 = Console.ReadLine();

        Console.WriteLine("Digite a idade: ");
        int idade2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o curso: ");
        string curso2 = Console.ReadLine();

        Console.WriteLine("Digite a nota: ");
        int nota2 = int.Parse(Console.ReadLine());

        Aluno aluno2 = new Aluno();
        aluno2.id = id2;
        aluno2.nome = nome2;
        aluno2.idade = idade2;
        aluno2.curso = curso2;
        aluno2.nota = nota2;

       
        Console.WriteLine("Digite o id: ");
        int id3 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o nome: ");
        string nome3 = Console.ReadLine();

        Console.WriteLine("Digite a idade: ");
        int idade3 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o curso: ");
        string curso3 = Console.ReadLine();

        Console.WriteLine("Digite a nota: ");
        int nota3 = int.Parse(Console.ReadLine());

        Aluno aluno3 = new Aluno();
        aluno3.id = id3;
        aluno3.nome = nome3;
        aluno3.idade = idade3;
        aluno3.curso = curso3;
        aluno3.nota = nota3;

        List<Aluno>alunos = new List<Aluno>();
        alunos.Add(aluno1);
        alunos.Add(aluno2);
        alunos.Add(aluno3);

        foreach(Aluno aluno in alunos)
        {
            aluno.ExibirInformacoes();
        }
    }
}