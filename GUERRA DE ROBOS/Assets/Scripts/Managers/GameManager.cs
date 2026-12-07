
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Input System")]
    public InputActionAsset controls;

    public RoboData[] Selecionados { get; private set; }
        = new RoboData[2];

    public int Vencedor { get; private set; } = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (Instance == this)
        {
            AbrirSelecao();
        }
    }

    public void IniciarPartida(RoboData p1, RoboData p2)
    {
        Selecionados[0] = p1;
        Selecionados[1] = p2;

        Vencedor = -1;

        SceneManager.LoadScene("Gameplay");
    }

    public void FinalizarPartida(int jogador)
    {
        Vencedor = jogador;

        SceneManager.LoadScene("Victory");
    }

    public void AbrirSelecao()
    {
        Vencedor = -1;

        SceneManager.LoadScene("Selection");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}