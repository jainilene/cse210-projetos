public class MetaLista : Meta
{
    private int _quantidadeRealizada;
    private int _quantidadeNecessaria;
    private int _bonus;

    public MetaLista(string nome, string descricao, int pontos,
        int quantidadeNecessaria, int bonus,
        int quantidadeRealizada = 0)
        : base(nome, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeRealizada = quantidadeRealizada;
    }

    public override int RegistrarEvento()
    {
        if (EstaCompleta())
        {
            return 0;
        }

        _quantidadeRealizada++;

        if (EstaCompleta())
        {
            return GetPontos() + _bonus;
        }

        return GetPontos();
    }

    public override bool EstaCompleta()
    {
        return _quantidadeRealizada >= _quantidadeNecessaria;
    }

    public override string ExibirDetalhes()
    {
        return base.ExibirDetalhes() +
            $" -- Realizado: {_quantidadeRealizada}/{_quantidadeNecessaria}";
    }

    public override string GetRepresentacao()
    {
        return $"MetaLista:{GetNome()}|{GetDescricao()}|{GetPontos()}|{_quantidadeNecessaria}|{_bonus}|{_quantidadeRealizada}";
    }
}