
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : Personagem
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody rb;

    private Vector2 movimento;
    private float velocidadeExtra = 0f;

    private Vector3 posicaoInicial;
    private bool renascendo = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        posicaoInicial = transform.position;
    }

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Debug.Log(
            "Jogador iniciado. Velocidade base: " + getVelocidade()
        );
    }

    public void OnMove(InputValue value)
    {
        movimento = value.Get<Vector2>();
    }

    public void AumentarVelocidade()
    {
        velocidadeExtra += 20f;

        Debug.Log(
            "Velocidade base: " + getVelocidade() +
            " | Extra: " + velocidadeExtra
        );
    }

    private void FixedUpdate()
    {
        float velocidadeFinal = getVelocidade() + velocidadeExtra;

        Vector3 direcao = new Vector3(
            movimento.x,
            0f,
            movimento.y
        );

        Vector3 velocidadeAtual = rb.linearVelocity;

        Vector3 velocidadeDesejada = direcao * velocidadeFinal;

        Vector3 diferenca = velocidadeDesejada -
            new Vector3(velocidadeAtual.x, 0f, velocidadeAtual.z);

        rb.AddForce(
            new Vector3(diferenca.x, 0f, diferenca.z),
            ForceMode.VelocityChange
        );

        if (spriteRenderer != null)
        {
            if (movimento.x > 0)
                spriteRenderer.flipX = false;
            else if (movimento.x < 0)
                spriteRenderer.flipX = true;
        }
    }

    // Método usado pelo GameManager ao carregar o jogo.
    public void RestaurarPosicao(Vector3 destino)
    {
        movimento = Vector2.zero;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = destino;
        transform.position = destino;

        Physics.SyncTransforms();

        Debug.Log("Jogador reposicionado em: " + destino);
    }

    public void Renascer()
    {
        if (renascendo) return;

        renascendo = true;

        SaveData dados = SaveSystem.Carregar(0);

        Vector3 destino = posicaoInicial;

        if (dados != null && dados.checkpointAtivado)
        {
            destino = new Vector3(
                dados.posicaoX,
                dados.posicaoY,
                dados.posicaoZ
            );

            PlayerCoins playerCoins =
                GetComponentInParent<PlayerCoins>();

            if (playerCoins == null)
                playerCoins = GetComponentInChildren<PlayerCoins>();

            if (playerCoins != null)
            {
                playerCoins.RestaurarProgresso(
                    dados.moedas,
                    dados.moedasColetadas
                );
            }

            Debug.Log("Retornando ao checkpoint!");
        }
        else
        {
            Debug.Log("Retornando ao início da fase!");
        }

        RestaurarPosicao(destino);

        renascendo = false;
    }
}
