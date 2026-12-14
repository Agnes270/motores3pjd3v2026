
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private Button[] botoes;
    private int botaoSelecionado = 0;
    private bool pausado = false;

    private void Start()
    {
        botoes = pausePanel.GetComponentsInChildren<Button>(true);

        if (botoes.Length >= 4)
        {
            botoes[0].onClick.AddListener(Continuar);
            botoes[1].onClick.AddListener(SalvarJogo);
            botoes[2].onClick.AddListener(CarregarJogo);
            botoes[3].onClick.AddListener(VoltarMenu);
        }
        else
        {
            Debug.LogError("Não foram encontrados os quatro botões!");
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (pausado)
                Continuar();
            else
                Pausar();
        }

        if (!pausado || botoes.Length < 4) return;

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
            botoes[botaoSelecionado].onClick.Invoke();
        }
    }

    private void SelecionarBotao()
    {
        if (botoes.Length == 0) return;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                botoes[botaoSelecionado].gameObject
            );

            botoes[botaoSelecionado].Select();
        }

        Debug.Log("Botão selecionado: " +
                  botoes[botaoSelecionado].name);
    }

    public void Pausar()
    {
        pausado = true;
        botaoSelecionado = 0;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        SelecionarBotao();
    }

    public void Continuar()
    {
        pausado = false;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SalvarJogo()
    {
        PlayerCoins player =
            FindFirstObjectByType<PlayerCoins>();

        if (player == null)
        {
            Debug.LogError("PlayerCoins não encontrado!");
            return;
        }

        // Recupera o último checkpoint.
        SaveData dados = SaveSystem.Carregar(0);

        if (dados == null || !dados.checkpointAtivado)
        {
            Debug.LogWarning("Ative um checkpoint antes de salvar!");
            return;
        }

        // Atualiza as moedas sem mudar a posição do checkpoint.
        dados.moedas = player.GetCoinCount();

        dados.moedasColetadas =
            player.GetMoedasColetadas();

        // Atualiza o salvamento do botão Carregar.
        SaveSystem.Salvar(dados, 1);

        Debug.Log(
            "Progresso salvo no checkpoint! Moedas: " +
            dados.moedas
        );
    }

    public void CarregarJogo()
    {
        SaveData dados = SaveSystem.Carregar(1);

        if (dados == null)
        {
            Debug.LogWarning("Nenhum jogo salvo no slot 1!");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        Time.timeScale = 1f;
        pausado = false;

        Debug.Log(
            "Carregando checkpoint! Moedas: " +
            dados.moedas
        );

        GameManager.Instance.CarregarJogoSalvo(dados);
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;
        pausado = false;

        GameManager.Instance.LoadScene("MenuPrincipal");
    }
}
