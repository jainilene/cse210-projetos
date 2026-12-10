public class MetaSimples : Meta
{
    private bool _completa;

    public MetaSimples(string nome, string descricao,
        int pontos, bool completa = false)
        : base(nome, descricao, pontos)
    {
        _completa = completa;
    }

    public override int RegistrarEvento()
    {
        if (!_completa)
        {
            _completa = true;
            return GetPontos();
        }

        return 0;
    }

    public override bool EstaCompleta()
    {
        return _completa;
    }

    public override string GetRepresentacao()
    {
        return $"MetaSimples:{GetNome()}|{GetDescricao()}|{GetPontos()}|{_completa}";
    }
}