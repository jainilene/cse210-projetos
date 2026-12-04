public class TarefaDeRedacao : Tarefa
{
    private string _titulo;

    public TarefaDeRedacao(string nome, string topico, string titulo) : base(nome, topico)
    {
        _titulo = titulo;
    }

    public string ObterInformacoesDaRedacao()
    {
        string info = ObterResumo() + "\n" + _titulo;
        return info;
    }
}