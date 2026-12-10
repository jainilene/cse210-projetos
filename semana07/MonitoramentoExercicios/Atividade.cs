public abstract class Atividade
{
    private string _data;
    private int _minutos;

    public Atividade(string data, int minutos)
    {
        _data = data;
        _minutos = minutos;
    }

    public int GetMinutos()
    {
        return _minutos;
    }

    public virtual double ObterDistancia()
    {
        return 0;
    }

    public virtual double ObterVelocidade()
    {
        return 0;
    }

    public virtual double ObterRitmo()
    {
        return 0;
    }

    public string ObterResumo()
    {
        return $"{_data} {GetType().Name} ({_minutos} min) - " +
               $"Distância: {ObterDistancia():F2} km, " +
               $"Velocidade: {ObterVelocidade():F2} km/h, " +
               $"Ritmo: {ObterRitmo():F2} min/km";
    }
}