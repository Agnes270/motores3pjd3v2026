using UnityEngine;
using UnityEngine.InputSystem;

public class AreaConclusao : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private string proximaFase = "Fase2";

    private bool jogadorNaArea = false;
    private bool carregando = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jogadorNaArea = true;

        Debug.Log("Você chegou ao final da fase! Aperte E para continuar.");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jogadorNaArea = false;
    }

    private void Update()
    {
        if (!jogadorNaArea || carregando)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            AvancarFase();
        }
    }

    private void AvancarFase()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        if (string.IsNullOrEmpty(proximaFase))
        {
            Debug.LogError("Nome da próxima fase não definido!");
            return;
        }

        carregando = true;

        Debug.Log("Carregando próxima fase: " + proximaFase);

        GameManager.Instance.LoadScene(proximaFase);
    }
}