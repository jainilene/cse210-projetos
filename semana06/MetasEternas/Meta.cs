public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string GetNome()
    {
        return _nome;
    }

    public string GetDescricao()
    {
        return _descricao;
    }

    public int GetPontos()
    {
        return _pontos;
    }

    public abstract int RegistrarEvento();

    public abstract bool EstaCompleta();

    public virtual string ExibirDetalhes()
    {
        string status = EstaCompleta() ? "X" : " ";

        return $"[{status}] {_nome} ({_descricao})";
    }

    public abstract string GetRepresentacao();
}