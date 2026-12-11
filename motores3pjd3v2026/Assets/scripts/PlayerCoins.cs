using System.Collections.Generic;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    [SerializeField] private int playerIndex = 1;

    private int coinCount = 0;
    private int estrelaCount = 0;

    private List<string> moedasColetadas = new List<string>();

    public void CollectCoin()
    {
        CollectCoin(1);
    }

    public void CollectCoin(int valor)
    {
        coinCount += valor;

        PlayerObserverManager.NotifyCoinCountChanged(
            playerIndex, coinCount
        );

        Debug.Log("Jogador " + playerIndex +
                  " - Moedas: " + coinCount);
    }

    public void CollectCoin(int valor, string moedaID)
    {
        CollectCoin(valor);

        if (!string.IsNullOrEmpty(moedaID) &&
            !moedasColetadas.Contains(moedaID))
        {
            moedasColetadas.Add(moedaID);
        }
    }

    public void ColetarEstrela()
    {
        estrelaCount++;

        PlayerObserverManager.NotifyStarCountChanged(
            playerIndex, estrelaCount
        );

        Debug.Log("Jogador " + playerIndex +
                  " - Estrelas: " + estrelaCount);
    }

    public int GetEstrelaCount()
    {
        return estrelaCount;
    }

    public int GetCoinCount()
    {
        return coinCount;
    }

    public List<string> GetMoedasColetadas()
    {
        return new List<string>(moedasColetadas);
    }

    public void RestaurarProgresso(int moedas, List<string> IDs)
    {
        coinCount = moedas;

        moedasColetadas = IDs != null
            ? new List<string>(IDs)
            : new List<string>();

        PlayerObserverManager.NotifyCoinCountChanged(
            playerIndex, coinCount
        );
    }
}