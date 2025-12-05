using System;

// -----------------------------------------
// ABSTRAÇÃO + ENCAPSULAMENTO
// -----------------------------------------
public abstract class Pessoa
{
    // Encapsulamento: atributos privados e protegidos
    protected string Nome;      // protegido: acessível nas subclasses
    private int idade;          // privado: só acessível pela própria classe

    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        this.idade = idade;
    }

    // Getter e Setter com lógica (encapsulamento)
    public int Idade
    {
        get { return idade; }
        set
        {
            if (value >= 0)
                idade = value;
            else
                Console.WriteLine("Idade não pode ser negativa!");
        }
    }

    // Método abstrato → força subclasses a implementarem
    public abstract void Apresentar();
}


// -----------------------------------------
// HERANÇA
// -----------------------------------------
public class Aluno : Pessoa
{
    public string Curso { get; set; }

    public Aluno(string nome, int idade, string curso)
        : base(nome, idade)     // herança
    {
        Curso = curso;
    }

    public override void Apresentar()
    {
        Console.WriteLine($"Olá, meu nome é {Nome}, tenho {Idade} anos e estudo {Curso}.");
    }
}

public class Professor : Pessoa
{
    public string Materia { get; set; }

    public Professor(string nome, int idade, string materia)
        : base(nome, idade)
    {
        Materia = materia;
    }

    public override void Apresentar()
    {
        Console.WriteLine($"Sou o professor {Nome}, tenho {Idade} anos e ensino {Materia}.");
    }
}


// -----------------------------------------
// TESTE DO PROGRAMA
// -----------------------------------------
public class Program
{
    public static void Main()
    {
        Aluno aluno1 = new Aluno("Maik", 18, "Programação");
        Professor prof1 = new Professor("Carlos", 40, "Matemática");

        aluno1.Apresentar();
        prof1.Apresentar();

        // Testando encapsulamento
        aluno1.Idade = 19;  // usando setter
        Console.WriteLine("Nova idade do aluno: " + aluno1.Idade);
    }
}
