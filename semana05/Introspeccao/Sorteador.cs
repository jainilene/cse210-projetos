using System;
using System.Collections.Generic;

public class Sorteador
{
    private List<string> _listaOriginal;
    private List<string> _listaDisponivel;
    private Random _random;

    public Sorteador(List<string> lista)
    {
        _listaOriginal = new List<string>(lista);
        _listaDisponivel = new List<string>(lista);
        _random = new Random();
    }

    public string Sortear()
    {
        if (_listaDisponivel.Count == 0)
        {
            _listaDisponivel =
                new List<string>(_listaOriginal);
        }

        int indice = _random.Next(
            _listaDisponivel.Count
        );

        string item = _listaDisponivel[indice];

        _listaDisponivel.RemoveAt(indice);

        return item;
    }
}