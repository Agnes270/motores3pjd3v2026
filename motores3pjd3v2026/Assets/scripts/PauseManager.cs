
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Painel de pausa")]
    [SerializeField] private GameObject pausePanel;

    private bool pausado = false;

    private void Start()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (pausado)
                Continuar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        pausado = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        pausado = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SalvarJogo()
    {
        PlayerCoins player = FindFirstObjectByType<PlayerCoins>();

        if (player == null)
        {
            Debug.LogError("Jogador não encontrado!");
            return;
        }

        SaveData dados = new SaveData();

        dados.faseAtual = SceneManager.GetActiveScene().name;
        dados.moedas = player.GetCoinCount();
        dados.moedasColetadas = player.GetMoedasColetadas();
        dados.checkpointAtivado = true;

        dados.posicaoX = player.transform.position.x;
        dados.posicaoY = player.transform.position.y;
        dados.posicaoZ = player.transform.position.z;

        SaveSystem.Salvar(dados, 1);
        SaveSystem.Salvar(dados, 0);

        Debug.Log("Jogo salvo no slot 1!");

    }

    public void CarregarJogo()
    {
        SaveData dados = SaveSystem.Carregar(1);

        if (dados == null)
        {
            Debug.LogWarning("Nenhum jogo salvo no slot 1!");
            return;
        }

        SaveSystem.Salvar(dados, 0);

        Time.timeScale = 1f;

        GameManager.Instance.LoadScene(dados.faseAtual);
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("MenuPrincipal");
    }
}
