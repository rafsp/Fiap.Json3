using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Fiap.Json3;

class Program
{

    static string caminhoArquivo = "produtos.json";
    static void Main(string[] args)
    {
        List<Produto> lista = new List<Produto>();
        

        int opcao;
        do
        {
            lista = CarregarProdutos();
            Console.WriteLine("======= MENU =======");
            Console.WriteLine("1. Listar Produtos");
            Console.WriteLine("2. Incluir Novo Produto");
            //Console.WriteLine("3. Alterar Produto");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    ListarProdutos(lista);
                    break;
                case 2:
                       IncluirProduto(lista);
                    break;
                case 0:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        } while (opcao != 0);
    }



        static List<Produto> CarregarProdutos()
    {
        if (File.Exists(caminhoArquivo))
        {
            string json = File.ReadAllText(caminhoArquivo);
            return JsonSerializer.Deserialize<List<Produto>>(json) ?? new List<Produto>();
        }

        return new List<Produto>();
    }

    static void IncluirProduto(List<Produto> produtos)
    {
        Produto novoProduto = new Produto();

        Console.Write("Digite o ID do produto: ");
        novoProduto.ProdutoId = int.Parse(Console.ReadLine());

        Console.Write("Digite o nome do produto: ");
        novoProduto.Nome = Console.ReadLine();

        Console.Write("Digite o preço do produto: ");
        novoProduto.Preco = double.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade: ");
        novoProduto.Quantidade = int.Parse(Console.ReadLine());

        produtos.Add(novoProduto);

        string json = JsonSerializer.Serialize(produtos);
        File.WriteAllText(caminhoArquivo, json);
        //SalvarProdutos(produtos);

        Console.WriteLine("Produto incluído com sucesso!");
    }

    static void ListarProdutos(List<Produto> produtos)
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado.");
            return;
        }

        foreach (Produto produto in produtos)
        {
            Console.WriteLine($"ID: {produto.ProdutoId}, Nome: {produto.Nome}, Preço: {produto.Preco:C}, Quantidade: {produto.Quantidade}");
        }
    }

}
