
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    public float intervalo = 3f;
    public int maximoMoedas = 8;
    public float limite = 7f;

    private float timer;

    private void Update()
    {
        if (RoundManager.Instance == null ||
            !RoundManager.Instance.Jogando)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= intervalo)
        {
            timer = 0f;

            if (transform.childCount < maximoMoedas)
                CriarMoeda();
        }
    }

    private void CriarMoeda()
    {
        Vector3 posicao = new Vector3(
            Random.Range(-limite, limite),
            0.5f,
            Random.Range(-limite, limite)
        );

        Instantiate(
            coinPrefab,
            posicao,
            Quaternion.Euler(90f, 0f, 0f),
            transform
        );
    }

    public void ResetarMoedas()
    {
        timer = 0f;

        foreach (Transform moeda in transform)
        {
            moeda.gameObject.SetActive(false);
            Destroy(moeda.gameObject);
        }
    }
}
