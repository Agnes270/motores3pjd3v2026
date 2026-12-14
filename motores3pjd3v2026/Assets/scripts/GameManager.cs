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

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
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

        // Carrega a fase e descarrega as cenas anteriores.
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);

        // Carrega a interface novamente.
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);

        Debug.Log("Fase carregada: " + sceneName);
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