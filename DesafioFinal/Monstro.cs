using DesafioFinal.Interfaces;

namespace DesafioFinal;

public class Monstro :Entidade
{
   
    public int Forca { get;  set; }

    public override void Atacar(ICombate alvo)
    {
        int dano = Forca;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} causando {Forca} de dano!");
        Console.WriteLine("");
        alvo.ReceberDano(Forca);
    }
}
