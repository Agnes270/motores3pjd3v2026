
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button[] botoes;

    private int botaoSelecionado = 0;
    private bool pausado = false;

    private void Start()
    {
        pausado = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (pausado)
                Continuar();
            else
                Pausar();
        }

        if (!pausado)
            return;

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            botaoSelecionado++;

            if (botaoSelecionado >= botoes.Length)
                botaoSelecionado = 0;

            SelecionarBotao();
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            botaoSelecionado--;

            if (botaoSelecionado < 0)
                botaoSelecionado = botoes.Length - 1;

            SelecionarBotao();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (botoes.Length > 0 &&
                botoes[botaoSelecionado] != null)
            {
                botoes[botaoSelecionado].onClick.Invoke();
            }
        }
    }

    private void SelecionarBotao()
    {
        if (botoes == null || botoes.Length == 0)
            return;

        if (botoes[botaoSelecionado] == null)
            return;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                botoes[botaoSelecionado].gameObject
            );
        }

        botoes[botaoSelecionado].Select();
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;

        pausePanel.SetActive(true);

        botaoSelecionado = 0;
        SelecionarBotao();
    }

    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
    }

    public void SalvarJogo()
    {
        Debug.Log("Salvando jogo...");

        SaveData dados = SaveSystem.Carregar(0);

        if (dados == null || !dados.checkpointAtivado)
        {
            Debug.LogWarning("Nenhum checkpoint para salvar!");
            return;
        }

        PlayerCoins jogadorMoedas =
            FindFirstObjectByType<PlayerCoins>();

        Player jogador =
            FindFirstObjectByType<Player>();

        if (jogadorMoedas == null || jogador == null)
        {
            Debug.LogError("Jogador não encontrado!");
            return;
        }

        dados.moedas = jogadorMoedas.GetCoinCount();

        dados.moedasColetadas =
            jogadorMoedas.GetMoedasColetadas();

        dados.posicaoX = jogador.transform.position.x;
        dados.posicaoY = jogador.transform.position.y;
        dados.posicaoZ = jogador.transform.position.z;

        SaveSystem.Salvar(dados, 1);

        Debug.Log("Jogo salvo no slot 1!");
    }

    public void CarregarJogo()
    {
        Debug.Log("1 - Botão CARREGAR pressionado!");

        Debug.Log("2 - Tentando buscar o save...");

        SaveData dados = SaveSystem.Carregar(0);

        Debug.Log("3 - Save encontrado? " + (dados != null));

        if (dados == null)
        {
            Debug.LogWarning("Save não encontrado!");
            return;
        }

        Debug.Log("4 - Checkpoint ativado? " +
                  dados.checkpointAtivado);

        if (!dados.checkpointAtivado)
        {
            Debug.LogWarning("Nenhum checkpoint salvo!");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        Time.timeScale = 1f;
        pausado = false;

        pausePanel.SetActive(false);

        Debug.Log("5 - Chamando GameManager!");

        GameManager.Instance.CarregarJogoSalvo(dados);
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;
        pausado = false;

        GameManager.Instance.LoadScene("MenuPrincipal");
    }
}
