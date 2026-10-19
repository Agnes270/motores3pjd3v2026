using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : Personagem
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody rb;

    private Vector2 movimento;
    private float velocidadeExtra = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
}