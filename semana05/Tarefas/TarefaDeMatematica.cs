public class TarefaDeMatematica : Tarefa
{
    private string _capitulo;
    private string _problemas;

    public TarefaDeMatematica(string nome, string topico, string capitulo, string problemas) : base(nome, topico)
    {
        _capitulo = capitulo;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        string tarefas = "Capitulo: " + _capitulo + " Problemas: " + _problemas;
        return tarefas;
    }
}