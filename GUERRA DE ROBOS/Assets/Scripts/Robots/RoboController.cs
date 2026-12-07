
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class RoboController : MonoBehaviour
{
    [Header("Dados do Robo")]
    public RoboData data;

    [Header("Configuracoes")]
    public LayerMask groundMask;
    public Renderer[] partesColoridas;

    private Rigidbody rb;
    private CapsuleCollider capsule;

    private InputActionMap actionMap;
    private InputAction moveAction;
    private InputAction attackAction;

    private RoboController inimigo;
    private Vector3 direcao = Vector3.forward;

    private float recarga;
    private float tempoEmpurrado;

    private bool podeJogar;
    private bool ataqueSolicitado;

    public int Moedas { get; private set; }

    public float Velocidade =>
        data.velocidade + Moedas * 0.25f;

    public float Forca =>
        data.forca + Moedas * 0.5f;

    public float ProgressoRecarga =>
        Mathf.Clamp01(1f - recarga / data.cooldown);

    public event Action OnChanged;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    public void Configurar(RoboData novoData,
        int jogador, bool secundaria)
    {
        data = novoData;

        rb.mass = data.massa;
        transform.localScale =
            Vector3.one * data.tamanho;

        Color cor = secundaria
            ? data.corSecundaria
            : data.corPrimaria;

        foreach (Renderer parte in partesColoridas)
        {
            parte.material.color = cor;
        }

        actionMap = GameManager.Instance.controls
            .FindActionMap("Player" + jogador, true);

        moveAction = actionMap.FindAction("Move", true);
        attackAction = actionMap.FindAction("Attack", true);

        actionMap.Enable();
    }

    public void DefinirInimigo(RoboController outro)
    {
        inimigo = outro;
    }

    private void Update()
    {
        if (!podeJogar) return;

        if (recarga > 0f)
        {
            recarga = Mathf.Max(
                0f, recarga - Time.deltaTime);

            OnChanged?.Invoke();
        }

        if (attackAction.WasPressedThisFrame()
            && recarga <= 0f)
        {
            ataqueSolicitado = true;
        }
    }

    private void FixedUpdate()
    {
        if (!podeJogar) return;

        tempoEmpurrado = Mathf.Max(
            0f, tempoEmpurrado - Time.fixedDeltaTime);

        Movimentar();

        if (ataqueSolicitado)
        {
            ataqueSolicitado = false;

            if (recarga <= 0f)
                Atacar();
        }
    }

    private void Movimentar()
    {
        if (tempoEmpurrado > 0f) return;

        bool noChao = Physics.Raycast(
            rb.position,
            Vector3.down,
            capsule.bounds.extents.y + 0.15f,
            groundMask
        );

        if (!noChao) return;

        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 movimento = new Vector3(
            input.x, 0f, input.y);

        movimento = Vector3.ClampMagnitude(
            movimento, 1f);

        if (movimento.sqrMagnitude > 0.01f)
        {
            direcao = movimento.normalized;

            Quaternion rotacao =
                Quaternion.LookRotation(direcao);

            rb.MoveRotation(rotacao);
        }

        Vector3 atual = rb.linearVelocity;

        Vector3 horizontal = new Vector3(
            atual.x, 0f, atual.z);

        Vector3 alvo = movimento * Velocidade;

        horizontal = Vector3.MoveTowards(
            horizontal,
            alvo,
            35f * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(
            horizontal.x, atual.y, horizontal.z);
    }

    private void Atacar()
    {
        recarga = data.cooldown;

        OnChanged?.Invoke();

        if (inimigo == null) return;

        float distancia = Vector3.Distance(
            transform.position,
            inimigo.transform.position
        );

        if (distancia > data.alcance) return;

        float proximidade = 1f -
            Mathf.Clamp01(distancia / data.alcance);

        float intensidade = Mathf.Lerp(
            0.45f, 1f, proximidade);

        Vector3 impulso =
            direcao * Forca * intensidade +
            Vector3.up * Forca * intensidade * 0.6f;

        inimigo.ReceberEmpurrao(impulso);
    }

    public void ReceberEmpurrao(Vector3 impulso)
    {
        tempoEmpurrado = 0.5f;

        rb.AddForce(impulso, ForceMode.Impulse);
    }

    public bool ColetarMoeda()
    {
        if (!podeJogar) return false;

        Moedas++;

        OnChanged?.Invoke();

        return true;
    }

    public void DefinirAtivo(bool ativo)
    {
        podeJogar = ativo;
        ataqueSolicitado = false;
    }

    public void ResetarRound(Transform spawn)
    {
        podeJogar = false;

        Moedas = 0;
        recarga = 0f;
        tempoEmpurrado = 0f;
        ataqueSolicitado = false;

        rb.position = spawn.position;
        rb.rotation = spawn.rotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        direcao = spawn.forward;

        OnChanged?.Invoke();
    }

    private void OnDestroy()
    {
        actionMap?.Disable();
    }
}