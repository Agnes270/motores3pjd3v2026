
using System.Collections;
using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    [SerializeField] private TMP_Text player1CoinText;
    [SerializeField] private TMP_Text player2CoinText;
    [SerializeField] private TMP_Text winnerText;

    private int player1Coins = 0;
    private int player2Coins = 0;

    private int player1Stars = 0;
    private int player2Stars = 0;

    private int totalMoedas;
    private bool vitoriaMostrada = false;

    private void OnEnable()
    {
        PlayerObserverManager.OnCoinCountChanged += UpdateCoins;
        PlayerObserverManager.OnStarCountChanged += UpdateStars;
        PlayerObserverManager.OnWinnerDecided += MostrarVencedor;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCoinCountChanged -= UpdateCoins;
        PlayerObserverManager.OnStarCountChanged -= UpdateStars;
        PlayerObserverManager.OnWinnerDecided -= MostrarVencedor;
    }

    private void Start()
    {
        AtualizarPlayer1();
        AtualizarPlayer2();

        totalMoedas = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        ).Length;

        if (winnerText != null)
        {
            winnerText.text = "";
            winnerText.gameObject.SetActive(false);
        }

        Debug.Log("Total de moedas da fase: " + totalMoedas);
    }

    private void UpdateCoins(int playerIndex, int amount)
    {
        if (playerIndex == 1)
        {
            player1Coins = amount;
            AtualizarPlayer1();
        }
        else if (playerIndex == 2)
        {
            player2Coins = amount;
            AtualizarPlayer2();
        }

        StartCoroutine(VerificarTodasMoedas());
    }

    private IEnumerator VerificarTodasMoedas()
    {
        yield return new WaitForEndOfFrame();

        if (vitoriaMostrada || totalMoedas <= 0)
            yield break;

        Coin[] moedasRestantes = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        if (moedasRestantes.Length == 0)
        {
            vitoriaMostrada = true;

            if (winnerText != null)
            {
                winnerText.gameObject.SetActive(true);
                winnerText.text =
                    "VITÓRIA!\nTodas as moedas foram coletadas!";
            }

            Debug.Log("VITÓRIA! Todas as moedas foram coletadas!");
        }
    }

    private void UpdateStars(int playerIndex, int amount)
    {
        if (playerIndex == 1)
        {
            player1Stars = amount;
            AtualizarPlayer1();
        }
        else if (playerIndex == 2)
        {
            player2Stars = amount;
            AtualizarPlayer2();
        }
    }

    private void AtualizarPlayer1()
    {
        if (player1CoinText != null)
        {
            player1CoinText.text =
                "Jogador 1\n" +
                "Moedas: " + player1Coins + "\n" +
                "Estrelas: " + player1Stars;
        }
    }

    private void AtualizarPlayer2()
    {
        if (player2CoinText != null)
        {
            player2CoinText.text =
                "Jogador 2\n" +
                "Moedas: " + player2Coins + "\n" +
                "Estrelas: " + player2Stars;
        }
    }

    private void MostrarVencedor(int playerIndex)
    {
        // Mantido para compatibilidade com o Observer antigo.
        // A vitória da fase agora é verificada pelas moedas.
    }
}
