
using System;
using System.Collections.Generic;

class Program
{
    // Lista que armazena os itens do pedido
    static List<string> pedidos = new List<string>();
    static List<double> valores = new List<double>();
    static List<int> quantidades = new List<int>();

    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("       PIZZARIA SABOR CASEIRO");
            Console.WriteLine("=================================");
            Console.WriteLine("1 - Visualizar Produtos");
            Console.WriteLine("2 - Visualizar Itens do Pedido");
            Console.WriteLine("3 - Remover Itens do Pedido");
            Console.WriteLine("4 - Finalizar Pedido");
            Console.WriteLine("=================================");
            Console.Write("Escolha uma opcao: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opcao invalida!");
                Console.ReadKey();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    VisualizarProdutos();
                    break;

                case 2:
                    VisualizarPedido();
                    break;

                case 3:
                    RemoverItem();
                    break;

                case 4:
                    FinalizarPedido();
                    break;

                default:
                    Console.WriteLine("Opcao invalida!");
                    Console.ReadKey();
                    break;
            }

        } while (opcao != 4);
    }

    // Menu de produtos
    static void VisualizarProdutos()
    {
        int opcao;
        int quantidade;
        string produto = "";
        double preco = 0;

        do
        {
            Console.Clear();

            Console.WriteLine("========== CARDAPIO ==========");
            Console.WriteLine("1 - Pizza");
            Console.WriteLine("2 - Bebidas");
            Console.WriteLine("3 - Voltar");
            Console.WriteLine("==============================");
            Console.Write("Escolha uma opcao: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opcao invalida!");
                Console.ReadKey();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    Console.Clear();

                    Console.WriteLine("========== PIZZAS ==========");
                    Console.WriteLine("1 - Calabresa");
                    Console.WriteLine("2 - Mussarela");
                    Console.WriteLine("3 - Frango com Catupiry");
                    Console.WriteLine("============================");
                    Console.Write("Escolha o sabor: ");

                    int sabor;

                    if (!int.TryParse(Console.ReadLine(), out sabor))
                    {
                        Console.WriteLine("Opcao invalida!");
                        Console.ReadKey();
                        break;
                    }

                    switch (sabor)
                    {
                        case 1:
                            produto = "Pizza Calabresa";
                            break;

                        case 2:
                            produto = "Pizza Mussarela";
                            break;

                        case 3:
                            produto = "Pizza Frango com Catupiry";
                            break;

                        default:
                            Console.WriteLine("Sabor invalido!");
                            Console.ReadKey();
                            continue;
                    }

                    Console.WriteLine("\nEscolha o tamanho:");
                    Console.WriteLine("1 - Pequena (R$ 25,00)");
                    Console.WriteLine("2 - Media (R$ 35,00)");
                    Console.WriteLine("3 - Grande (R$ 45,00)");
                    Console.Write("Opcao: ");

                    int tamanho;

                    if (!int.TryParse(Console.ReadLine(), out tamanho))
                    {
                        Console.WriteLine("Opcao invalida!");
                        Console.ReadKey();
                        break;
                    }

                    switch (tamanho)
                    {
                        case 1:
                            produto += " Pequena";
                            preco = 25;
                            break;

                        case 2:
                            produto += " Media";
                            preco = 35;
                            break;

                        case 3:
                            produto += " Grande";
                            preco = 45;
                            break;

                        default:
                            Console.WriteLine("Tamanho invalido!");
                            Console.ReadKey();
                            continue;
                    }

                    AdicionarPedido(produto, preco);
                    break;

                case 2:
                    Console.Clear();

                    Console.WriteLine("========== BEBIDAS ==========");
                    Console.WriteLine("1 - Refrigerante 2L (R$ 12,00)");
                    Console.WriteLine("2 - Suco (R$ 7,00)");
                    Console.WriteLine("3 - Agua (R$ 4,00)");
                    Console.WriteLine("=============================");
                    Console.Write("Escolha uma bebida: ");

                    int bebida;

                    if (!int.TryParse(Console.ReadLine(), out bebida))
                    {
                        Console.WriteLine("Opcao invalida!");
                        Console.ReadKey();
                        break;
                    }

                    switch (bebida)
                    {
                        case 1:
                            produto = "Refrigerante 2L";
                            preco = 12;
                            break;

                        case 2:
                            produto = "Suco";
                            preco = 7;
                            break;

                        case 3:
                            produto = "Agua";
                            preco = 4;
                            break;

                        default:
                            Console.WriteLine("Bebida invalida!");
                            Console.ReadKey();
                            continue;
                    }

                    AdicionarPedido(produto, preco);
                    break;

                case 3:
                    break;

                default:
                    Console.WriteLine("Opcao invalida!");
                    Console.ReadKey();
                    break;
            }

        } while (opcao != 3);
    }

    // Adicionar produtos ao pedido
    static void AdicionarPedido(string produto, double preco)
    {
        Console.Write("\nDigite a quantidade: ");

        int quantidade;

        if (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
        {
            Console.WriteLine("Quantidade invalida!");
            Console.ReadKey();
            return;
        }

        pedidos.Add(produto);
        valores.Add(preco);
        quantidades.Add(quantidade);

        Console.WriteLine("\nProduto adicionado com sucesso!");
        Console.ReadKey();
    }

    // Visualizar pedido
    static void VisualizarPedido()
    {
        Console.Clear();

        Console.WriteLine("========== SEU PEDIDO ==========");

        if (pedidos.Count == 0)
        {
            Console.WriteLine("Nenhum item no pedido.");
        }
        else
        {
            double total = 0;

            for (int i = 0; i < pedidos.Count; i++)
            {
                double subtotal = valores[i] * quantidades[i];
                total += subtotal;

                Console.WriteLine(
                    (i + 1) + " - " + pedidos[i] +
                    " | Quantidade: " + quantidades[i] +
                    " | Subtotal: R$ " + subtotal.ToString("F2")
                );
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("TOTAL: R$ " + total.ToString("F2"));
        }

        Console.WriteLine("================================");
        Console.WriteLine("Pressione qualquer tecla...");
        Console.ReadKey();
    }

    // Remover itens
    static void RemoverItem()
    {
        Console.Clear();

        Console.WriteLine("========== REMOVER ITEM ==========");

        if (pedidos.Count == 0)
        {
            Console.WriteLine("Nao existem itens para remover.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < pedidos.Count; i++)
        {
            Console.WriteLine(
                (i + 1) + " - " + pedidos[i] +
                " | Quantidade: " + quantidades[i]
            );
        }

        Console.Write("\nDigite o numero do item que deseja remover: ");

        int escolha;

        if (!int.TryParse(Console.ReadLine(), out escolha) ||
            escolha < 1 || escolha > pedidos.Count)
        {
            Console.WriteLine("Item invalido!");
            Console.ReadKey();
            return;
        }

        pedidos.RemoveAt(escolha - 1);
        valores.RemoveAt(escolha - 1);
        quantidades.RemoveAt(escolha - 1);

        Console.WriteLine("\nItem removido com sucesso!");
        Console.ReadKey();
    }

    // Finalizar pedido
    static void FinalizarPedido()
    {
        Console.Clear();

        Console.WriteLine("========== FINALIZACAO ==========");

        if (pedidos.Count == 0)
        {
            Console.WriteLine("Nao e possivel finalizar um pedido vazio.");
            Console.ReadKey();
            return;
        }

        double total = 0;

        Console.WriteLine("\nRESUMO DO PEDIDO:\n");

        for (int i = 0; i < pedidos.Count; i++)
        {
            double subtotal = valores[i] * quantidades[i];
            total += subtotal;

            Console.WriteLine(
                pedidos[i] +
                " | Qtd: " + quantidades[i] +
                " | R$ " + subtotal.ToString("F2")
            );
        }

        Console.WriteLine("\n================================");
        Console.WriteLine("VALOR TOTAL: R$ " + total.ToString("F2"));
        Console.WriteLine("================================");
        Console.WriteLine("Pedido finalizado com sucesso!");
        Console.WriteLine("Obrigado por escolher nossa pizzaria!");

        Console.ReadKey();
    }
}
