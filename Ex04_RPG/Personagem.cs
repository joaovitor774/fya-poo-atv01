public class Personagem
{
    private string nome;
    private string classe;
    private int nivel;
    private double vidaAtual;
    private double vidaMaxima;

    public Personagem(string nome, string classe)
    {
        this.nome = nome;
        this.classe = classe;
        this.nivel = 1;

        if (classe == "Guerreiro")
            vidaMaxima = 150;
        else
            vidaMaxima = 80;

        vidaAtual = vidaMaxima;
    }

    public void ReceberDano(double pontos)
    {
        if (vidaAtual <= 0) return;

        vidaAtual -= pontos;

        if (vidaAtual < 0)
            vidaAtual = 0;
    }

    public void Curar(double pontos)
    {
        if (vidaAtual <= 0) return;

        vidaAtual += pontos;

        if (vidaAtual > vidaMaxima)
            vidaAtual = vidaMaxima;
    }

    public void SubirNivel()
    {
        if (vidaAtual <= 0) return;

        nivel++;
        vidaMaxima *= 1.10;
        vidaAtual = vidaMaxima;
    }

    public override string ToString()
    {
        return $"{nome} ({classe}) - Lvl {nivel} - HP: {vidaAtual}/{vidaMaxima}";
    }
}