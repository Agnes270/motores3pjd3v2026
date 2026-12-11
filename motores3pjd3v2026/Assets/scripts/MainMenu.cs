using UnityEngine;
using System.IO;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Apaga o salvamento automático antigo (slot 0)
        string caminho = Path.Combine(
            Application.persistentDataPath,
            "save0.dat"
        );

        if (File.Exists(caminho))
        {
            File.Delete(caminho);
            Debug.Log("Autosave antigo apagado. Novo jogo iniciado!");
        }

        GameManager.Instance.LoadScene("GetStarted_Scene");
    }

    public void QuitGame()
    {
        Debug.Log("Saiu do jogo");
        Application.Quit();
    }
}