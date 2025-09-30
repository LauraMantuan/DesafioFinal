namespace DesafioFinal.Interfaces
{
    public interface ICombate
    {
        public string Nome { get;}
        public int PontosDeVida { get; }

        void Atacar(ICombate alvo);
        void ReceberDano(int dano);
    }
}
