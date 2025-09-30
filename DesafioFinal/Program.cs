using System.Security.Cryptography.X509Certificates;

namespace DesafioFinal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seja bem-vindo(a) ao jogo!");
            Console.WriteLine("Escreva o nome do seu herói: ");
            string nome = Console.ReadLine();

            Console.WriteLine("\nEscolha a classe do seu herói:");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");
            int opcao = int.Parse(Console.ReadLine());

            Heroi heroi = new Heroi();
                   

            switch (opcao)
            {
                case 1:
                    heroi.Nome = nome;
                    heroi.Classe = TipoClasse.Guerreiro;
                    heroi.PontosDeVida = 200;
                    heroi.Forca = 30;
                    break;
                case 2:
                    heroi.Nome = nome;
                    heroi.Classe = TipoClasse.Mago;
                    heroi.PontosDeVida = 150;
                    heroi.Forca = 30;
                    break;

                case 3:
                    heroi.Nome = nome;
                    heroi.Classe = TipoClasse.Arqueiro;
                    heroi.PontosDeVida = 100;
                    heroi.Forca = 15;
                    break;

                    }

            Monstro orc = new Monstro {Nome = "Orc", PontosDeVida = 80, Forca = 10 };

            while(heroi.PontosDeVida > 0 && orc.PontosDeVida > 0)
            {
                Console.WriteLine($"Heroi {nome} possui {heroi.PontosDeVida} pontos de vida");
                Console.WriteLine($"Monstro {orc.Nome} possui {orc.PontosDeVida} pontos de vida");

                Console.WriteLine("\nO que você deseja fazer?");
                Console.WriteLine("\n1- Atacar o orc");
                Console.WriteLine("\n2-Usar Poção de vida");
                string acao = Console.ReadLine();

                switch (acao)
                {
                    case "1":
                        heroi.Atacar(orc);
                        break;
                    case "2":
                        heroi.UsarPocao();
                        break;
                     default:
                        Console.WriteLine("Ação inválida! Tente novamente.");
                        continue;
                }

                if (orc.PontosDeVida > 0)
                {
                    orc.Atacar(heroi);
                }
               
            }

            if (heroi.PontosDeVida > 0)
                Console.WriteLine($"\n{heroi.Nome} venceu! Meus Parabéns");
            else
                Console.WriteLine($"\n{orc.Nome} venceu! E o seu herói foi derrotado :(");



        }
    }
}
