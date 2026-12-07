
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool coletada;

    private void Update()
    {
        transform.Rotate(
            0f, 90f * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (coletada) return;

        RoboController robo =
            other.GetComponentInParent<RoboController>();

        if (robo != null && robo.ColetarMoeda())
        {
            coletada = true;

            Destroy(gameObject);
        }
    }
}
