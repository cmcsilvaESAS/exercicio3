using System;
using System.Collections.Generic; //coleções

namespace Exercicio3
{
    class Program
    {
        static void Main()
        {
            int opcao;
            int id = 1;
            string nome;
            string nacionalidade;

            // Variável para guardar um único artista
            Artista artista = null;

            // Criar uma lista de artistas
            List<Artista> artistas = new List<Artista>();

            do
            {
                // Apresentar o menu
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("0 - Sair do programa");
                Console.WriteLine("1 - Criar artista");
                Console.WriteLine("2 - Listar todos os artistas");

                Console.Write("Escolha uma opção: ");

                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("\nA terminar o programa...");
                        break;

                    case 1:
                        // Pedir os dados do artista
                        Console.Write("\nNome do artista: ");
                        nome = Console.ReadLine();

                        Console.Write("Nacionalidade: ");
                        nacionalidade = Console.ReadLine();

                        // Criar o objeto artista
                        artista = new Artista(id, nome, nacionalidade);

                        // Adicionar o artista à lista
                        artistas.Add(artista);

                        Console.WriteLine("\nArtista registado com sucesso!");

                        Console.WriteLine("\n--- Dados do Artista ---");
                        artista.Apresentar();

                        id++;
                        break;

                    case 2:
                        // Listar artista
                        Console.WriteLine("\n===== LISTA DE ARTISTAS =====");

                        if (artistas.Count == 0)
                        {
                            Console.WriteLine("Não existem artistas registados.");
                        }
                        else
                        {
                            foreach (Artista a in artistas)
                            {
                                //a.Apresentar();
                                Console.WriteLine(a.Nome);
                                Console.WriteLine(a.Nacionalidade);
                                Console.WriteLine("----------------------");
                            }

                        }
                        break;

                    default:

                        Console.WriteLine("\nOpção inválida!");
                        break;
                }

            } while (opcao != 0);
        }
    }

}

