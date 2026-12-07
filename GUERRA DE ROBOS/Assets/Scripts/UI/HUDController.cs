
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Jogador 1")]
    public TMP_Text nomeP1;
    public TMP_Text placarP1;
    public TMP_Text moedasP1;
    public Slider recargaP1;

    [Header("Jogador 2")]
    public TMP_Text nomeP2;
    public TMP_Text placarP2;
    public TMP_Text moedasP2;
    public Slider recargaP2;

    [Header("Partida")]
    public TMP_Text roundText;
    public TMP_Text mensagemText;

    private RoundManager manager;

    private void Start()
    {
        manager = RoundManager.Instance;

        manager.OnChanged += AtualizarHUD;

        AtualizarHUD();
    }

    private void AtualizarHUD()
    {
        nomeP1.text = manager.P1.data.nome;
        nomeP2.text = manager.P2.data.nome;

        placarP1.text = manager.VitoriasP1.ToString();
        placarP2.text = manager.VitoriasP2.ToString();

        moedasP1.text = "Moedas: " + manager.P1.Moedas;
        moedasP2.text = "Moedas: " + manager.P2.Moedas;

        recargaP1.value = manager.P1.ProgressoRecarga;
        recargaP2.value = manager.P2.ProgressoRecarga;

        roundText.text = "ROUND " + manager.RoundAtual;

        mensagemText.text = manager.Mensagem;
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.OnChanged -= AtualizarHUD;
        }
    }
}
