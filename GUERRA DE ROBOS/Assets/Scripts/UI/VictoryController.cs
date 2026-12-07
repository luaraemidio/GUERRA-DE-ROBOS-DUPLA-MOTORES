
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class VictoryController : MonoBehaviour
{
    public TMP_Text vencedorText;
    public TMP_Text roboText;

    private InputActionMap mapP1;
    private InputActionMap mapP2;

    private bool retornando;

    private void Start()
    {
        GameManager gm = GameManager.Instance;

        int vencedor = gm.Vencedor;

        RoboData robo =
            gm.Selecionados[vencedor];

        vencedorText.text =
            "JOGADOR " + (vencedor + 1) +
            " VENCEU!";

        roboText.text = robo.nome;

        bool secundaria =
            vencedor == 1 &&
            gm.Selecionados[0] == gm.Selecionados[1];

        roboText.color = secundaria
            ? robo.corSecundaria
            : robo.corPrimaria;

        mapP1 = gm.controls.FindActionMap(
            "Player1", true);

        mapP2 = gm.controls.FindActionMap(
            "Player2", true);

        mapP1.Enable();
        mapP2.Enable();
    }

    private void Update()
    {
        if (retornando) return;

        bool confirmarP1 = mapP1
            .FindAction("Confirm")
            .WasPressedThisFrame();

        bool confirmarP2 = mapP2
            .FindAction("Confirm")
            .WasPressedThisFrame();

        if (confirmarP1 || confirmarP2)
        {
            retornando = true;

            GameManager.Instance.AbrirSelecao();
        }
    }

    private void OnDisable()
    {
        mapP1?.Disable();
        mapP2?.Disable();
    }
}
