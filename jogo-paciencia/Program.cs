using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicioPaciencia
{
    class Carta
    {
        private int numero;
        private char naipe;

        public int Numero
        {
            get { return numero; }
            set { numero = value; }
        }
        public char Naipe
        {
            get { return naipe; }
            set { naipe = value; }
        }

        public override string ToString()
        {
            return numero + "" + naipe;
        }
    }
    internal class Program
    {
        static void ImprimirMesaJogo(Queue<Carta> MonteCompra, Dictionary<int, Stack<Carta>> Fundacoes, Stack<Carta>[] Colunas)
        {
            Console.WriteLine("Impressão da mesa: ");

            Console.WriteLine();

            if (MonteCompra.Count == 0)
                Console.WriteLine("[ ]");
            else
                Console.WriteLine(MonteCompra.Peek());

            Console.WriteLine();

            for (int i = 8; i < 12; i++)
            {
                if (Fundacoes[i].Count == 0)
                    Console.Write("[ ]");
                else
                    Console.Write(Fundacoes[i].Peek() + "\t");
            }

            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < Colunas.Length; i++)
            {
                if (Colunas[i].Count == 0)
                    Console.Write("[ ]");
                else
                    Console.Write(Colunas[i].Peek() + "\t");
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        static void ImprimirHistoricoMovimentos(List<string> movimentos)
        {
            foreach (string movimento in movimentos)
                Console.WriteLine(movimento);
        }

        static void Main(string[] args)
        {
            int numeroCartasColunas = 28, numeroCartasComprar = 24;
            int numeroCartasAdicionar = 1, numeroColunas = 7;

            Stack<Carta>[] colunas = new Stack<Carta>[numeroColunas];

            // logica p/ adicionar no arquivo
            Dictionary<int, Stack<Carta>> fundacoes = new Dictionary<int, Stack<Carta>>();
            fundacoes.Add(8, new Stack<Carta>());
            fundacoes.Add(9, new Stack<Carta>());
            fundacoes.Add(10, new Stack<Carta>());
            fundacoes.Add(11, new Stack<Carta>());

            Queue<Carta> monteCompra = new Queue<Carta>();

            using (StreamReader reader = new StreamReader("cartas.txt", Encoding.UTF8))
            {
                for (int i = 0; i < numeroColunas; i++)
                {
                    colunas[i] = new Stack<Carta>();

                    for (int j = 0; j < numeroCartasAdicionar; j++)
                    {
                        string linha = reader.ReadLine();
                        string[] partes = linha.Split(';');

                        int numero = int.Parse(partes[0].Trim());
                        char naipe = char.Parse(partes[1].Trim());

                        Carta carta = new Carta();
                        carta.Numero = numero;
                        carta.Naipe = naipe;
                        colunas[i].Push(carta);
                    }

                    numeroCartasColunas -= numeroCartasAdicionar;

                    numeroCartasAdicionar++;
                }

                for (int i = 0; i < numeroCartasComprar; i++)
                {
                    string linha = reader.ReadLine();
                    string[] partes = linha.Split(';');

                    int numero = int.Parse(partes[0].Trim());
                    char naipe = char.Parse(partes[1].Trim());

                    Carta carta = new Carta();
                    carta.Numero = numero;
                    carta.Naipe = naipe;
                    monteCompra.Enqueue(carta);
                }
            }

            int x, y;
            List<string> movimentos = new List<string>();
            do
            {
                ImprimirMesaJogo(monteCompra, fundacoes, colunas);

                Console.WriteLine("Informe x: ");
                x = int.Parse(Console.ReadLine());

                Console.WriteLine("Informe y: ");
                y = int.Parse(Console.ReadLine());

                bool movimentoValido = false;

                if (x == 7)
                {
                    if (monteCompra.Count == 0)
                    {
                        Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                    }
                    else if (y == 8 && monteCompra.Peek().Naipe == 'C')
                    {
                        if (fundacoes[8].Count == 0 || monteCompra.Peek().Numero < fundacoes[8].Peek().Numero)
                        {
                            fundacoes[8].Push(monteCompra.Dequeue());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 9 && monteCompra.Peek().Naipe == 'O')
                    {
                        if (fundacoes[9].Count == 0 || monteCompra.Peek().Numero < fundacoes[9].Peek().Numero)
                        {
                            fundacoes[9].Push(monteCompra.Dequeue());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 10 && monteCompra.Peek().Naipe == 'P')
                    {
                        if (fundacoes[10].Count == 0 || monteCompra.Peek().Numero < fundacoes[10].Peek().Numero)
                        {
                            fundacoes[10].Push(monteCompra.Dequeue());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 11 && monteCompra.Peek().Naipe == 'E')
                    {
                        if (fundacoes[11].Count == 0 || monteCompra.Peek().Numero < fundacoes[11].Peek().Numero)
                        {
                            fundacoes[11].Push(monteCompra.Dequeue());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y >= 0 && y <= 6)
                    {
                        if (colunas[y].Count == 0)
                        {
                            colunas[y].Push(monteCompra.Dequeue());
                            movimentoValido = true;
                        }
                        else
                        {
                            bool origemVermelha = (monteCompra.Peek().Naipe == 'C' || monteCompra.Peek().Naipe == 'O');
                            bool destinoPreta = (colunas[y].Peek().Naipe == 'P' || colunas[y].Peek().Naipe == 'E');
                            bool origemPreta = (monteCompra.Peek().Naipe == 'P' || monteCompra.Peek().Naipe == 'E');
                            bool destinoVermelha = (colunas[y].Peek().Naipe == 'C' || colunas[y].Peek().Naipe == 'O');

                            if (((origemVermelha && destinoPreta) || (origemPreta && destinoVermelha)) &&
                                monteCompra.Peek().Numero == colunas[y].Peek().Numero + 1)
                            {
                                colunas[y].Push(monteCompra.Dequeue());
                                movimentoValido = true;
                            }
                            else
                            {
                                Console.WriteLine("Movimentação inválida");
                            }
                        }
                    }
                    else if (y == 7)
                    {
                        Carta remover = monteCompra.Dequeue();
                        monteCompra.Enqueue(remover);
                        movimentoValido = true;
                    }
                    else
                    {
                        Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                    }
                }
                else if (x >= 0 && x < 7)
                {
                    if (colunas[x].Count == 0)
                    {
                        Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                    }
                    else if (y == 8 && colunas[x].Peek().Naipe == 'C')
                    {
                        if (fundacoes[8].Count == 0 || colunas[x].Peek().Numero < fundacoes[8].Peek().Numero)
                        {
                            fundacoes[8].Push(colunas[x].Pop());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 9 && colunas[x].Peek().Naipe == 'O')
                    {
                        if (fundacoes[9].Count == 0 || colunas[x].Peek().Numero < fundacoes[9].Peek().Numero)
                        {
                            fundacoes[9].Push(colunas[x].Pop());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 10 && colunas[x].Peek().Naipe == 'P')
                    {
                        if (fundacoes[10].Count == 0 || colunas[x].Peek().Numero < fundacoes[10].Peek().Numero)
                        {
                            fundacoes[10].Push(colunas[x].Pop());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y == 11 && colunas[x].Peek().Naipe == 'E')
                    {
                        if (fundacoes[11].Count == 0 || colunas[x].Peek().Numero < fundacoes[11].Peek().Numero)
                        {
                            fundacoes[11].Push(colunas[x].Pop());
                            movimentoValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                        }
                    }
                    else if (y >= 0 && y <= 6 && y != x)
                    {
                        if (colunas[y].Count == 0)
                        {
                            colunas[y].Push(colunas[x].Pop());
                            movimentoValido = true;
                        }
                        else
                        {
                            bool origemVermelha = (colunas[x].Peek().Naipe == 'C' || colunas[x].Peek().Naipe == 'O');
                            bool destinoPreta = (colunas[y].Peek().Naipe == 'P' || colunas[y].Peek().Naipe == 'E');
                            bool origemPreta = (colunas[x].Peek().Naipe == 'P' || colunas[x].Peek().Naipe == 'E');
                            bool destinoVermelha = (colunas[y].Peek().Naipe == 'C' || colunas[y].Peek().Naipe == 'O');

                            if (((origemVermelha && destinoPreta) || (origemPreta && destinoVermelha)) &&
                                colunas[x].Peek().Numero == colunas[y].Peek().Numero + 1)
                            {
                                colunas[y].Push(colunas[x].Pop());
                                movimentoValido = true;
                            }
                            else
                            {
                                Console.WriteLine("Movimentação inválida");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                    }
                }
                else
                {
                    Console.WriteLine("Movimentação inválida!! Tente novamente!!");
                }

                if (movimentoValido)
                {
                    movimentos.Add(x.ToString() + "," + y.ToString());
                }

                if (fundacoes[8].Count != 0 && fundacoes[8].Peek().Numero == 1 &&
                    fundacoes[9].Count != 0 && fundacoes[9].Peek().Numero == 1 &&
                    fundacoes[10].Count != 0 && fundacoes[10].Peek().Numero == 1 &&
                    fundacoes[11].Count != 0 && fundacoes[11].Peek().Numero == 1)
                {
                    break;
                }

            } while (true);

            ImprimirHistoricoMovimentos(movimentos);
        }
    }
}