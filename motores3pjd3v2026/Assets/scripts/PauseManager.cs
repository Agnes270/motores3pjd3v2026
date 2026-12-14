using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool pausado = false;

    private void Start()
    {
        Debug.Log("PAUSE MANAGER INICIOU!");

        if (pausePanel != null)
            pausePanel.SetActive(false);
        else
            Debug.LogError("PausePanel não foi conectado!");
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log("TECLA P DETECTADA!");

            pausado = !pausado;

            pausePanel.SetActive(pausado);
            Time.timeScale = pausado ? 0f : 1f;
        }
    }
}