public class Tarefa
{
    private string _nomeEstudante;
    private string _topico;

    public Tarefa(string nome, string topico)
    {
        _nomeEstudante = nome;
        _topico = topico;
    }

    public void SetNomeEstudante(string nome)
    {
        _nomeEstudante = nome;
    }

    public void SetTopico(string topico)
    {
        _topico = topico;
    }

    public string ObterResumo()
    {
        string resumo = _nomeEstudante + " - " + _topico;
        return resumo;
    }
}