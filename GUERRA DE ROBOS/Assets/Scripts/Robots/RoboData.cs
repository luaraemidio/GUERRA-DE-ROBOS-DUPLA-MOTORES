
using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo",
    menuName = "Guerra de Robos/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identificacao")]
    public string nome;
    public GameObject prefab;

    [Header("Aparencia")]
    public Color corPrimaria = Color.blue;
    public Color corSecundaria = Color.red;
    public float tamanho = 1f;

    [Header("Atributos")]
    public float velocidade = 6f;
    public float forca = 12f;
    public float massa = 1.5f;
    public float alcance = 3f;
    public float cooldown = 2.5f;
}