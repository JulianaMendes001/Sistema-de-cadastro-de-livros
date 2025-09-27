// O que este programa faz: Cadastra livros numa biblioteca.
using System;
using System.Collections.Generic; // Precisamos usar a Lista (List<T>) para guardar os livros.

// --------------------------------------------------------------------------------
// 1. CLASSE LIVRO: Define a estrutura de um Livro.
// --------------------------------------------------------------------------------
public class Livro
{
    // Atributos (campos) privados. O 'private' serve para proteger o dado (Encapsulamento).
    private string _titulo;
    private string _autor;
    private string _isbn;

    // --------------------------------------------------
    // MÉTODO DE INICIALIZAÇÃO: Chamado na hora que criamos um objeto Livro.
    // --------------------------------------------------
    // Ele garante que o Livro nasça com um Título, Autor e ISBN.
    public Livro(string novoTitulo, string novoAutor, string novoIsbn)
    {
        // Atribuição: Guarda os valores recebidos nos campos privados.
        _titulo = novoTitulo;
        _autor = novoAutor;
        _isbn = novoIsbn;
    }

    // --------------------------------------------------
    // PROPRIEDADES: É o caminho público para ler e, às vezes, mudar os atributos privados.
    // --------------------------------------------------

    // Título: Permite a leitura e a escrita (modificação).
    public string Titulo
    {
        get { return _titulo; } // 'get': Permite a leitura do Título.
        set { _titulo = value; } // 'set': Permite mudar o Título.
    }

    // Autor: Permite a leitura e a escrita.
    public string Autor
    {
        get { return _autor; } // 'get': Permite a leitura do Autor.
        set { _autor = value; } // 'set': Permite mudar o Autor.
    }

    // ISBN: Apenas leitura ('get'). Não pode ser modificado depois de criado.
    public string Isbn
    {
        get { return _isbn; } // 'get': Permite a leitura do ISBN.
        // Não tem 'set' para proteger o ISBN (Encapsulamento).
    }

    // --------------------------------------------------
    // MÉTODO PÚBLICO: Ação que o Livro pode fazer.
    // --------------------------------------------------
    // Mostra as informações do próprio livro.
    public void ExibirDetalhes()
    {
        Console.WriteLine($"  -> Título: {Titulo}");
        Console.WriteLine($"  -> Autor: {Autor}");
        Console.WriteLine("  -> ISBN: {Isbn}");
        Console.WriteLine("----------------------------------");
    }
}

// --------------------------------------------------------------------------------
// 2. CLASSE BIBLIOTECA: Gerencia a coleção de objetos Livro.
// --------------------------------------------------------------------------------
public class Biblioteca
{
    // Atributo privado que guarda a lista de todos os livros.
    private List<Livro> _acervo;

    // --------------------------------------------------
    // MÉTODO DE INICIALIZAÇÃO da Biblioteca.
    // --------------------------------------------------
    // Quando a Biblioteca é criada, a lista de livros é preparada.
    public Biblioteca()
    {
        _acervo = new List<Livro>(); // Cria a lista vazia para começar a guardar os livros.
    }

    // --------------------------------------------------
    // MÉTODO PÚBLICO: Adicionar um Livro.
    // --------------------------------------------------
    // Recebe um objeto Livro e o adiciona na lista privada.
    public void AdicionarLivro(Livro novoLivro)
    {
        _acervo.Add(novoLivro);
        Console.WriteLine($"[SUCESSO] Livro '{novoLivro.Titulo}' adicionado ao acervo.");
    }

    // --------------------------------------------------
    // MÉTODO PÚBLICO: Listar todos os Livros.
    // --------------------------------------------------
    public void ListarLivros()
    {
        Console.WriteLine("\n=== LISTA DE LIVROS ATUAL ===");

        // Verifica se a lista tem algo.
        if (_acervo.Count == 0)
        {
            Console.WriteLine("[INFO] A lista de livros está vazia.");
            return; // Sai daqui.
        }

        // Passa por cada objeto Livro dentro da lista.
        foreach (Livro livro in _acervo)
        {
            // Pede para o próprio objeto Livro mostrar seus detalhes.
            livro.ExibirDetalhes();
        }

        Console.WriteLine("====================================\n");
    }
}

// --------------------------------------------------------------------------------
// CLASSE PRINCIPAL (Program): Onde o programa roda.
// --------------------------------------------------------------------------------
public class Program
{
    public static void Main(string[] args)
    {
        // 1. Cria o objeto (instância) da Biblioteca.
        Console.WriteLine("Iniciando o sistema de Biblioteca...");
        Biblioteca minhaBiblioteca = new Biblioteca();

        // 2. Cria dois objetos (instâncias) da classe Livro, passando os dados de inicialização.
        Console.WriteLine("\nCriando os livros...");

        // Livro 1
        Livro livro1 = new Livro("A Arte da Programação", "Ada Love", "978-8575225000");

        // Livro 2
        Livro livro2 = new Livro("C# Para Iniciantes", "Bill Gates", "978-0134670000");

        // Demonstração: Mudando o Título usando a Propriedade 'set'.
        livro2.Titulo = "C# Moderno e Simples";
        Console.WriteLine($"[INFO] O título do Livro 2 foi mudado para: {livro2.Titulo}");

        // 3. Usa o método da Biblioteca para adicionar os objetos Livro.
        minhaBiblioteca.AdicionarLivro(livro1);
        minhaBiblioteca.AdicionarLivro(livro2);

        // 4. Usa o método da Biblioteca para mostrar tudo.
        minhaBiblioteca.ListarLivros();
    }
}
