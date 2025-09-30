using DesafioFinal.Interfaces;

namespace DesafioFinal
{
    public abstract class Entidade: ICombate
    {
        public string Nome { get; set; }
        public int PontosDeVida { get;  set; }

        public void ReceberDano(int dano)
        {
            PontosDeVida -= dano;
            if (PontosDeVida < 0)
                PontosDeVida = 0;
            Console.WriteLine($"Você recebeu {dano} de dano! Tome cuidado");
            Console.WriteLine("");
        }   

        public abstract void Atacar(ICombate alvo);

    }
}
