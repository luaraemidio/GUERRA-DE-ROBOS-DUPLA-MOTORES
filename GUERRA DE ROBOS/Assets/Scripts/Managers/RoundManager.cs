
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance
    { get; private set; }

    [Header("Pontos de nascimento")]
    public Transform spawnP1;
    public Transform spawnP2;

    [Header("Configuracoes")]
    public CoinSpawner coinSpawner;
    public float alturaDerrota = -4f;
    public float intervaloRound = 1.5f;

    public RoboController P1 { get; private set; }
    public RoboController P2 { get; private set; }

    private Rigidbody rbP1;
    private Rigidbody rbP2;

    public int VitoriasP1 { get; private set; }
    public int VitoriasP2 { get; private set; }

    public int RoundAtual { get; private set; } = 1;

    public bool Jogando { get; private set; }

    public string Mensagem { get; private set; } = "";

    public event Action OnChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (Instance != this) return;

        CriarJogadores();

        P1.OnChanged += Notificar;
        P2.OnChanged += Notificar;

        StartCoroutine(IniciarRound());

        SceneManager.LoadScene(
            "GUI", LoadSceneMode.Additive);
    }

    private void CriarJogadores()
    {
        RoboData data1 =
            GameManager.Instance.Selecionados[0];

        RoboData data2 =
            GameManager.Instance.Selecionados[1];

        P1 = Instantiate(
            data1.prefab,
            spawnP1.position,
            spawnP1.rotation
        ).GetComponent<RoboController>();

        P2 = Instantiate(
            data2.prefab,
            spawnP2.position,
            spawnP2.rotation
        ).GetComponent<RoboController>();

        P1.name = "Player1";
        P2.name = "Player2";

        P1.Configurar(data1, 1, false);
        P2.Configurar(data2, 2, data1 == data2);

        P1.DefinirInimigo(P2);
        P2.DefinirInimigo(P1);

        rbP1 = P1.GetComponent<Rigidbody>();
        rbP2 = P2.GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!Jogando) return;

        bool caiuP1 = rbP1.position.y < alturaDerrota;
        bool caiuP2 = rbP2.position.y < alturaDerrota;

        if (caiuP1 && caiuP2)
        {
            EncerrarRound(-1);
        }
        else if (caiuP1)
        {
            EncerrarRound(1);
        }
        else if (caiuP2)
        {
            EncerrarRound(0);
        }
    }

    private IEnumerator IniciarRound()
    {
        Jogando = false;

        RoundAtual = VitoriasP1 + VitoriasP2 + 1;

        P1.DefinirAtivo(false);
        P2.DefinirAtivo(false);

        P1.ResetarRound(spawnP1);
        P2.ResetarRound(spawnP2);

        coinSpawner.ResetarMoedas();

        Physics.SyncTransforms();

        Mensagem = "ROUND " + RoundAtual;

        Notificar();

        yield return new WaitForFixedUpdate();
        yield return new WaitForSeconds(0.5f);

        Mensagem = "";

        Jogando = true;

        P1.DefinirAtivo(true);
        P2.DefinirAtivo(true);

        Notificar();
    }

    private void EncerrarRound(int vencedor)
    {
        if (!Jogando) return;

        Jogando = false;

        P1.DefinirAtivo(false);
        P2.DefinirAtivo(false);

        if (vencedor == 0)
        {
            VitoriasP1++;
            Mensagem = "Jogador 1 venceu o round!";
        }
        else if (vencedor == 1)
        {
            VitoriasP2++;
            Mensagem = "Jogador 2 venceu o round!";
        }
        else
        {
            Mensagem = "Empate! Repetindo o round.";
        }

        Notificar();

        StartCoroutine(ProximoRound());
    }

    private IEnumerator ProximoRound()
    {
        yield return new WaitForSeconds(intervaloRound);

        if (VitoriasP1 >= 2)
        {
            GameManager.Instance.FinalizarPartida(0);
        }
        else if (VitoriasP2 >= 2)
        {
            GameManager.Instance.FinalizarPartida(1);
        }
        else
        {
            yield return StartCoroutine(IniciarRound());
        }
    }

    private void Notificar()
    {
        OnChanged?.Invoke();
    }

    private void OnDestroy()
    {
        if (P1 != null)
            P1.OnChanged -= Notificar;

        if (P2 != null)
            P2.OnChanged -= Notificar;

        if (Instance == this)
            Instance = null;
    }
}
