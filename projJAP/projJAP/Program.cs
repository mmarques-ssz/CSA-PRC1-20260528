using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projJAP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
               Jogo do Acertou: Perdeu!
               Desenvolvido por Marco Aurélio
               Em 28/05/2026 n o Lab 213
            */
            int oculto;
            int palpite;
            int li;
            int ls;
            int vez;
            int qtde;
            Random r = new Random();

            // Inicialização dos limites do intervalo e da vez do jogador
            li = 1;
            ls = 100;
            vez = 1;

            // Entrada e validação do número oculto
            /*
            do
            {
                Console.Write("Jogador neutro, digite número entre {0} e {1}: ", li, ls);
                oculto = int.Parse(Console.ReadLine());
            }
            while (oculto <= li || oculto >= ls);
            */

            oculto = r.Next(2, 100);

            do
            {
                Console.Write("Quantos jogadores? (2 até 5) ");
                qtde = int.Parse(Console.ReadLine());
            }
            while (qtde < 2 || qtde > 5);

            // Looping principal do programa (até que perca)
            do
            {
                // Entrada e validação do palpite
                do
                {
                    Console.Write("Jogador {0}, digite número entre {1} e {2}: ", vez, li, ls);
                    palpite = int.Parse(Console.ReadLine());
                }
                while (palpite <= li || palpite >= ls);

                // Recomposição dos limites / Mensagem de "Perdeu"
                if (palpite < oculto)
                {
                    li = palpite;
                }
                else
                {
                    if (palpite > oculto)
                    {
                        ls = palpite;
                    }
                    else
                    {
                        Console.WriteLine("Parabéns jogador {0}, você perdeu!!!", vez);
                    }
                }

                // Troca a vez do jogador
                vez++;
                if (vez > qtde)
                {
                    vez = 1;
                }
            }
            while (oculto != palpite);
        }
    }
}
