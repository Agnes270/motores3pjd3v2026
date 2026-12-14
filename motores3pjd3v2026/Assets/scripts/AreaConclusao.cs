using UnityEngine;
using UnityEngine.InputSystem;

public class AreaConclusao : MonoBehaviour
{
    [SerializeField] private string proximaFase = "Fase2";

    private bool jogadorNaArea = false;
    private bool faseConcluida = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Coin[] moedas = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        if (moedas.Length > 0)
        {
            Debug.Log("Ainda existem moedas na fase!");
            return;
        }

        jogadorNaArea = true;
        faseConcluida = true;

        Debug.Log("Fase concluída! Aperte E para continuar.");
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorNaArea = false;
        }
    }

    private void Update()
    {
        if (!jogadorNaArea || !faseConcluida) return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            SalvarEAvancar();
        }
    }

    private void SalvarEAvancar()
    {
        PlayerCoins player = FindFirstObjectByType<PlayerCoins>();

        if (player == null)
        {
            Debug.LogError("PlayerCoins não encontrado!");
            return;
        }

        SaveData dados = new SaveData();

        dados.faseAtual = proximaFase;
        dados.checkpointAtivado = false;
        dados.moedas = player.GetCoinCount();
        dados.moedasColetadas = player.GetMoedasColetadas();

        SaveSystem.Salvar(dados, 0);

        GameManager.Instance.LoadScene(proximaFase);
    }
}