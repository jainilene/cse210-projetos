public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return GetPontos();
    }

    public override bool EstaCompleta()
    {
        return false;
    }

    public override string GetRepresentacao()
    {
        return $"MetaEterna:{GetNome()}|{GetDescricao()}|{GetPontos()}";
    }
}