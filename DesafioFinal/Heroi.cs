using DesafioFinal.Interfaces;

namespace DesafioFinal;

public class Heroi : Entidade
{
    public TipoClasse Classe { get; set; }
    public int Forca { get; set; }


    public override void Atacar(ICombate alvo)
    {
        int dano = Forca;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} causando {dano} de dano!");
        Console.WriteLine("");
        alvo.ReceberDano(dano);
    }

    public void UsarPocao()
    {
        
        PontosDeVida += 20;
        Console.WriteLine($"{Nome} usou uma poção e recuperou 20 pontos de vida!");
        Console.WriteLine("");
    }
    public void UsarPocao(int pontosDeCura)
    {
        PontosDeVida += pontosDeCura;
        Console.WriteLine($"{Nome} usou uma poção e recuperou {pontosDeCura} pontos de vida!");

    }
}




