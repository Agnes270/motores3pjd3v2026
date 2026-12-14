
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.InputSystem;

public class AtaqueRobo : MonoBehaviour
{
    [Header("Configuracao do tiro")]
    [SerializeField] private Bala prefabBala;
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private float intervaloTiros = 0.5f;
    [SerializeField] private float distanciaMaxima = 20f;

    private ObjectPool<Bala> poolBalas;
    private float proximoTiro;

    private void Awake()
    {
        poolBalas = new ObjectPool<Bala>(
            CriarBala,
            bala => bala.gameObject.SetActive(true),
            bala => bala.gameObject.SetActive(false),
            bala => Destroy(bala.gameObject),
            true,
            10,
            50
        );
    }

    private Bala CriarBala()
    {
        Bala novaBala = Instantiate(prefabBala);
        novaBala.ConfigurarPool(DevolverBala);
        return novaBala;
    }

    private void Update()
    {
        if (prefabBala == null) return;

        if (Keyboard.current == null) return;

        // Só dispara quando apertar F
        if (!Keyboard.current.fKey.wasPressedThisFrame)
            return;

        if (Time.time < proximoTiro)
            return;

        Coin moeda = EncontrarMoedaMaisProxima();

        if (moeda == null) return;

        AtirarNaMoeda(moeda);

        proximoTiro = Time.time + intervaloTiros;
    }

    private Coin EncontrarMoedaMaisProxima()
    {
        Coin[] moedas = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        Coin maisProxima = null;
        float menorDistancia = distanciaMaxima;

        foreach (Coin moeda in moedas)
        {
            if (moeda == null ||
                !moeda.gameObject.activeInHierarchy)
                continue;

            float distancia = Vector3.Distance(
                transform.position,
                moeda.transform.position
            );

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                maisProxima = moeda;
            }
        }

        return maisProxima;
    }

    private void AtirarNaMoeda(Coin moeda)
    {
        Vector3 origem = pontoDisparo != null
            ? pontoDisparo.position
            : transform.position + Vector3.up * 0.5f;

        Vector3 destino = moeda.transform.position;

        Vector3 direcao = (destino - origem).normalized;

        Bala bala = poolBalas.Get();

        bala.transform.position = origem;
        bala.transform.rotation = Quaternion.LookRotation(direcao);

        bala.Atirar(direcao);
    }

    private void DevolverBala(Bala bala)
    {
        poolBalas.Release(bala);
    }
}
