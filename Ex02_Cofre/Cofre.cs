public class Cofre
{
    private string dono;
    private string senha;
    private bool estaAberto;
    private int tentativasErradas;

    public bool EstaAberto => estaAberto;

    public Cofre(string dono, string senha)
    {
        this.dono = dono;
        this.senha = senha;
        this.estaAberto = false;
        this.tentativasErradas = 0;
    }

    public string Abrir(string senhaInformada)
    {
        if (tentativasErradas >= 3)
            return "Cofre Bloqueado";

        if (senhaInformada == senha)
        {
            estaAberto = true;
            tentativasErradas = 0;
            return "Cofre aberto!";
        }
        else
        {
            tentativasErradas++;
            return "Senha incorreta!";
        }
    }

    public void Fechar()
    {
        estaAberto = false;
    }

    public string AlterarSenha(string senhaAntiga, string novaSenha)
    {
        if (!estaAberto)
            return "Abra o cofre primeiro.";

        if (senhaAntiga == senha)
        {
            senha = novaSenha;
            return "Senha alterada!";
        }

        return "Senha antiga incorreta.";
    }
}