
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RobotSelection : MonoBehaviour
{
    [Header("Robos disponiveis")]
    public RoboData[] robos;

    [Header("Interface Player 1")]
    public TMP_Text nomeP1;
    public TMP_Text statusP1;
    public TMP_Text confirmacaoP1;

    [Header("Interface Player 2")]
    public TMP_Text nomeP2;
    public TMP_Text statusP2;
    public TMP_Text confirmacaoP2;

    private int indiceP1;
    private int indiceP2 = 1;

    private bool confirmadoP1;
    private bool confirmadoP2;
    private bool iniciando;

    private InputActionMap mapP1;
    private InputActionMap mapP2;

    private void Start()
    {
        InputActionAsset controls =
            GameManager.Instance.controls;

        mapP1 = controls.FindActionMap(
            "Player1", true);

        mapP2 = controls.FindActionMap(
            "Player2", true);

        mapP1.Enable();
        mapP2.Enable();

        AtualizarInterface();
    }

    private void Update()
    {
        if (iniciando) return;

        ProcessarJogador(
            mapP1,
            ref indiceP1,
            ref confirmadoP1
        );

        ProcessarJogador(
            mapP2,
            ref indiceP2,
            ref confirmadoP2
        );

        if (confirmadoP1 && confirmadoP2)
        {
            iniciando = true;

            GameManager.Instance.IniciarPartida(
                robos[indiceP1],
                robos[indiceP2]
            );
        }
    }

    private void ProcessarJogador(
        InputActionMap map,
        ref int indice,
        ref bool confirmado)
    {
        bool alterou = false;

        if (map.FindAction("Cancel")
            .WasPressedThisFrame())
        {
            confirmado = false;
            alterou = true;
        }

        if (!confirmado)
        {
            if (map.FindAction("Previous")
                .WasPressedThisFrame())
            {
                indice = (indice - 1 + robos.Length)
                    % robos.Length;

                alterou = true;
            }

            if (map.FindAction("Next")
                .WasPressedThisFrame())
            {
                indice = (indice + 1)
                    % robos.Length;

                alterou = true;
            }

            if (map.FindAction("Confirm")
                .WasPressedThisFrame())
            {
                confirmado = true;
                alterou = true;
            }
        }

        if (alterou)
            AtualizarInterface();
    }

    private void AtualizarInterface()
    {
        RoboData robo1 = robos[indiceP1];
        RoboData robo2 = robos[indiceP2];

        nomeP1.text = robo1.nome;
        nomeP2.text = robo2.nome;

        statusP1.text = GerarStatus(robo1);
        statusP2.text = GerarStatus(robo2);

        nomeP1.color = robo1.corPrimaria;

        nomeP2.color = robo1 == robo2
            ? robo2.corSecundaria
            : robo2.corPrimaria;

        confirmacaoP1.text = confirmadoP1
            ? "CONFIRMADO"
            : "Aguardando confirmacao";

        confirmacaoP2.text = confirmadoP2
            ? "CONFIRMADO"
            : "Aguardando confirmacao";
    }

    private string GerarStatus(RoboData robo)
    {
        return
            "Velocidade: " + robo.velocidade +
            "\nForca: " + robo.forca +
            "\nMassa: " + robo.massa +
            "\nTamanho: " + robo.tamanho +
            "\nRecarga: " + robo.cooldown + "s";
    }

    private void OnDisable()
    {
        mapP1?.Disable();
        mapP2?.Disable();
    }
}
