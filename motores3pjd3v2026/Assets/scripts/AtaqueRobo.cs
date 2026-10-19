
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class AtaqueRobo : MonoBehaviour
{
    [Header("Configuracao do ataque")]
    public float distanciaMaxima = 5f;
    public float forcaMaxima = 15f;
    public float forcaVertical = 7f;
    public float tempoRecarga = 2f;

    private float proximoAtaque;

    public void OnAttack(InputValue value)
    {
        if (!value.isPressed)
            return;

        Debug.Log("ATAQUE RECEBIDO POR: " + gameObject.name);

        if (Time.time < proximoAtaque)
        {
            Debug.Log("Ataque ainda recarregando!");
            return;
        }

        proximoAtaque = Time.time + tempoRecarga;
        Atacar();
    }

    private void Atacar()
    {
        AtaqueRobo[] robos =
            FindObjectsByType<AtaqueRobo>(FindObjectsSortMode.None);

        Debug.Log("Robos encontrados: " + robos.Length);

        foreach (AtaqueRobo robo in robos)
        {
            if (robo == this)
                continue;

            Rigidbody rbAdversario =
                robo.GetComponent<Rigidbody>();

            if (rbAdversario == null)
            {
                Debug.LogWarning(
                    "O adversario nao possui Rigidbody: " + robo.name
                );
                continue;
            }

            Vector3 diferenca =
                robo.transform.position - transform.position;

            float distancia = diferenca.magnitude;

            Debug.Log(
                "Adversario: " + robo.name +
                " | Distancia: " + distancia
            );

            if (distancia > distanciaMaxima)
            {
                Debug.Log("Adversario fora do alcance!");
                continue;
            }

            
            Vector3 direcao = transform.forward;
            direcao.y = 0f;

            if (direcao.sqrMagnitude < 0.001f)
            {
                Debug.LogWarning(
                    "A direcao frontal do atacante e invalida!"
                );
                continue;
            }

            direcao.Normalize();

          
            float proporcao =
                1f - Mathf.Clamp01(distancia / distanciaMaxima);

            float forca = forcaMaxima * proporcao;
            float impulsoVertical = forcaVertical * proporcao;

            Vector3 impulso =
                direcao * forca +
                Vector3.up * impulsoVertical;

            rbAdversario.WakeUp();

            rbAdversario.AddForce(
                impulso,
                ForceMode.Impulse
            );

            Debug.Log(
                "IMPULSO APLICADO EM: " + robo.name +
                " | Impulso: " + impulso +
                " | Velocidade: " + rbAdversario.linearVelocity
            );
        }
    }
}
