using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Configuracao da moeda")]
    [SerializeField] private int tirosNecessarios = 5;
    [SerializeField] private int valor = 1;

    [Header("Identificacao")]
    [SerializeField] private string moedaID;

    private int tirosRecebidos = 0;
    private bool coletada = false;

    public void ReceberTiro()
    {
        if (coletada) return;

        tirosRecebidos++;

        int tirosFaltando = Mathf.Max(
            0, tirosNecessarios - tirosRecebidos
        );

        Debug.Log(
            "Moeda: " + tirosRecebidos +
            "/" + tirosNecessarios +
            " tiros | Faltam: " + tirosFaltando
        );

        if (tirosRecebidos >= tirosNecessarios)
        {
            coletada = true;

            PlayerCoins playerCoins =
                FindFirstObjectByType<PlayerCoins>();

            if (playerCoins != null)
            {
                playerCoins.CollectCoin(valor, moedaID);

                Debug.Log(
                    "Moeda coletada! +" + valor +
                    " pontos | Total: " +
                    playerCoins.GetCoinCount()
                );
            }

            Destroy(gameObject);
        }
    }

    public string GetMoedaID()
    {
        return moedaID;
    }
}