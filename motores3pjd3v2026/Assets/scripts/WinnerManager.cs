using UnityEngine;

public class WinnerManager : MonoBehaviour
{
    private int player1Coins = 0;
    private int player2Coins = 0;

    private void OnEnable()
    {
        PlayerObserverManager.OnCoinCountChanged += AtualizarMoedas;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCoinCountChanged -= AtualizarMoedas;
    }

    private void AtualizarMoedas(int playerIndex, int amount)
    {
        if (playerIndex == 1)
        {
            player1Coins = amount;
        }
        else if (playerIndex == 2)
        {
            player2Coins = amount;
        }
    }

    public void VerificarVencedor()
    {
        Debug.Log(
            "FIM DA PARTIDA | Player 1: " +
            player1Coins +
            " moedas | Player 2: " +
            player2Coins +
            " moedas"
        );

        if (player1Coins > player2Coins)
        {
            PlayerObserverManager.NotifyWinnerDecided(1);
        }
        else if (player2Coins > player1Coins)
        {
            PlayerObserverManager.NotifyWinnerDecided(2);
        }
        else
        {
            PlayerObserverManager.NotifyWinnerDecided(0);
        }
    }
}