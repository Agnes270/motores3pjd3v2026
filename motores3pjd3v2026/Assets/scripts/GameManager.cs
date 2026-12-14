
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Iniciando,
        MenuPrincipal,
        Gameplay
    }

    public GameState currentState;
    public PlayerInput playerInput;

    private SaveData dadosParaCarregar;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += AoCarregarCena;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.Iniciando);
        LoadScene("Splash");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
        }
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;
        Debug.Log("Estado atual: " + currentState);
    }

    public void LoadScene(string sceneName)
    {
        if (sceneName == "GetStarted_Scene" ||
            sceneName == "Fase2")
        {
            CarregarFase(sceneName);
            return;
        }

        SceneManager.LoadScene(sceneName);

        if (sceneName == "MenuPrincipal")
        {
            ChangeState(GameState.MenuPrincipal);
        }
    }

    public void CarregarFase(string sceneName)
    {
        ChangeState(GameState.Gameplay);

        SceneManager.LoadScene(
            sceneName,
            LoadSceneMode.Single
        );

        SceneManager.LoadScene(
            "GUI",
            LoadSceneMode.Additive
        );

        Debug.Log("Fase carregada: " + sceneName);
    }

    public void CarregarJogoSalvo(SaveData dados)
    {
        if (dados == null)
        {
            Debug.LogError("Dados salvos não encontrados!");
            return;
        }

        if (string.IsNullOrEmpty(dados.faseAtual))
        {
            Debug.LogError("A fase salva está vazia!");
            return;
        }

        dadosParaCarregar = dados;

        CarregarFase(dados.faseAtual);
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (dadosParaCarregar == null)
            return;

        if (cena.name != dadosParaCarregar.faseAtual)
            return;

        StartCoroutine(RestaurarJogo());
    }

    private IEnumerator RestaurarJogo()
    {
        yield return new WaitForEndOfFrame();

        if (dadosParaCarregar == null)
            yield break;

        PlayerCoins jogador =
            FindFirstObjectByType<PlayerCoins>();

        if (jogador == null)
        {
            Debug.LogError("PlayerCoins não encontrado!");
            yield break;
        }

        Vector3 posicaoSalva = new Vector3(
            dadosParaCarregar.posicaoX,
            dadosParaCarregar.posicaoY,
            dadosParaCarregar.posicaoZ
        );

        jogador.RestaurarProgresso(
            dadosParaCarregar.moedas,
            dadosParaCarregar.moedasColetadas
        );

        Rigidbody rb = jogador.GetComponent<Rigidbody>();

        if (rb == null)
            rb = jogador.GetComponentInParent<Rigidbody>();

        if (rb == null)
            rb = jogador.GetComponentInChildren<Rigidbody>();

        if (rb != null)
        {
            rb.position = posicaoSalva;
            rb.linearVelocity = Vector3.zero;
        }
        else
        {
            jogador.transform.position = posicaoSalva;
        }

        Coin[] moedas = FindObjectsOfType<Coin>();

        foreach (Coin moeda in moedas)
        {
            string id = moeda.GetMoedaID();

            if (!string.IsNullOrEmpty(id) &&
                dadosParaCarregar.moedasColetadas != null &&
                dadosParaCarregar.moedasColetadas.Contains(id))
            {
                Destroy(moeda.gameObject);
            }
        }

        Debug.Log("Jogo carregado! Posição e moedas restauradas!");

        dadosParaCarregar = null;
    }

    public void AssignPlayerInput(PlayerInput input)
    {
        playerInput = input;
        Debug.Log("Input conectado!");
    }

    public void QuitGame()
    {
        Debug.Log("Saindo do jogo");
        Application.Quit();
    }
}
