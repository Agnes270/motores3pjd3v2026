using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public string faseAtual;

    public int moedas;

    public bool checkpointAtivado;

    public float posicaoX;
    public float posicaoY;
    public float posicaoZ;

    public List<string> moedasColetadas = new List<string>();
}