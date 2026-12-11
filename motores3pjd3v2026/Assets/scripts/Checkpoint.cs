using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    private bool ativado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (ativado) return;

        if (!other.CompareTag("Player")) return;

        PlayerCoins playerCoins =
            other.GetComponentInParent<PlayerCoins>();

        if (playerCoins == null)
        {
            Debug.LogError("PlayerCoins não encontrado no jogador!");
            return;
        }

        SaveData dados = new SaveData();

        dados.faseAtual = SceneManager.GetActiveScene().name;
        dados.moedas = playerCoins.GetCoinCount();
        dados.checkpointAtivado = true;

        dados.posicaoX = transform.position.x;
        dados.posicaoY = transform.position.y;
        dados.posicaoZ = transform.position.z;

        dados.moedasColetadas =
            playerCoins.GetMoedasColetadas();

        SaveSystem.Salvar(dados, 0);

        ativado = true;

        Debug.Log("Checkpoint ativado! Progresso salvo no slot 0.");
    }
}