using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    [SerializeField] private int playerIndex = 1;

    private int coinCount = 0;
    private int estrelaCount = 0;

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
}