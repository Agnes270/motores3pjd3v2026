using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Bala : MonoBehaviour
{
    [SerializeField] private float velocidade = 15f;
    [SerializeField] private float tempoVida = 3f;

    private Action<Bala> devolverAoPool;
    private Vector3 direcao;
    private float tempoDecorrido;
    private bool jaAtingiu;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    public void ConfigurarPool(Action<Bala> callback)
    {
        devolverAoPool = callback;
    }

    public void Atirar(Vector3 direcaoTiro)
    {
        direcao = direcaoTiro.normalized;
        tempoDecorrido = 0f;
        jaAtingiu = false;
    }

    private void Update()
    {
        if (jaAtingiu) return;

        transform.position += direcao * velocidade * Time.deltaTime;

        tempoDecorrido += Time.deltaTime;

        if (tempoDecorrido >= tempoVida)
        {
            Devolver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (jaAtingiu) return;

        Coin moeda = other.GetComponentInParent<Coin>();

        if (moeda != null)
        {
            jaAtingiu = true;
            moeda.ReceberTiro();
            Devolver();
        }
    }

    private void Devolver()
    {
        if (devolverAoPool != null)
            devolverAoPool(this);
        else
            gameObject.SetActive(false);
    }
}