
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Reflection;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    public class RespawnPlayer : MonoBehaviour
    {
        [Tooltip("The Y position threshold at which the player will respawn.")]
        public float yThreshold = -5f;

        private Vector3 _startingPosition;
        private Quaternion _startingRotation;

        private CharacterController _characterController;
        private Rigidbody _rb;

        public CinemachineCamera vCam;

        private ThirdPersonController _thirdPersonController;
        public AudioClip respawnSound;

        private bool _respawning = false;

        private void Start()
        {
            // Salva a posição e a rotação inicial
            _startingPosition = transform.position;
            _startingRotation = transform.rotation;

            // Obtém os componentes
            _characterController = GetComponent<CharacterController>();
            _rb = GetComponent<Rigidbody>();

            _thirdPersonController = GetComponent<ThirdPersonController>();

            if (_characterController == null)
            {
                Debug.LogError("CharacterController não encontrado!");
            }

            if (_thirdPersonController == null)
            {
                Debug.LogError("ThirdPersonController não encontrado!");
            }
        }

        private void Update()
        {
            // Verifica se o jogador caiu abaixo do limite
            if (transform.position.y < yThreshold && !_respawning)
            {
                Respawn();
            }
        }

        private void Respawn()
        {
            _respawning = true;

            // Carrega o salvamento automático
            SaveData dados = SaveSystem.Carregar(0);

            // SEM CHECKPOINT: reinicia a fase inteira
            if (dados == null || !dados.checkpointAtivado)
            {
                Debug.Log("Sem checkpoint! Reiniciando a fase.");

                if (respawnSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        respawnSound,
                        transform.position
                    );
                }

                // Reinicia a fase pelo GameManager
                // para carregar também a interface GUI
                GameManager.Instance.LoadScene(
                    SceneManager.GetActiveScene().name
                );

                return;
            }

            // COM CHECKPOINT: recupera a posição salva
            Vector3 destino = new Vector3(
                dados.posicaoX,
                dados.posicaoY,
                dados.posicaoZ
            );

            PlayerCoins playerCoins = GetComponent<PlayerCoins>();

            if (playerCoins == null)
            {
                playerCoins = GetComponentInChildren<PlayerCoins>();
            }

            // Recupera a pontuação e as moedas coletadas
            if (playerCoins != null)
            {
                playerCoins.RestaurarProgresso(
                    dados.moedas,
                    dados.moedasColetadas
                );
            }

            Debug.Log("Retornando ao checkpoint!");

            // Desativa o CharacterController
            if (_characterController != null)
            {
                _characterController.enabled = false;
            }

            // Posiciona o jogador no checkpoint
            Quaternion rotacao = Quaternion.Euler(0f, 90f, 0f);

            transform.SetPositionAndRotation(destino, rotacao);

            // Zera as velocidades físicas, se houver Rigidbody
            if (_rb != null)
            {
                _rb.position = destino;
                _rb.rotation = rotacao;
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
            }

            Physics.SyncTransforms();

            // Reativa o CharacterController
            if (_characterController != null)
            {
                _characterController.enabled = true;
            }

            // Zera a velocidade vertical
            ResetVerticalVelocity();

            // Reinicia a rotação da câmera
            if (_thirdPersonController != null)
            {
                _thirdPersonController.ResetCameraRotation(90f);
            }

            // Reproduz o som
            if (respawnSound != null)
            {
                AudioSource.PlayClipAtPoint(respawnSound, destino);
            }

            Debug.Log("Posição de renascimento: " + destino);

            _respawning = false;
        }

        private void ResetVerticalVelocity()
        {
            if (TryGetComponent<ThirdPersonController>(
                out ThirdPersonController controller))
            {
                var verticalVelocityField =
                    typeof(ThirdPersonController).GetField(
                        "_verticalVelocity",
                        BindingFlags.NonPublic | BindingFlags.Instance
                    );

                if (verticalVelocityField != null)
                {
                    verticalVelocityField.SetValue(controller, 0f);
                }
            }
        }
    }
}
