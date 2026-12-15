
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int cantidadMonedas = 5;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerCoins monedasJugador = collision.GetComponent<PlayerCoins>();

            if (monedasJugador != null)
            {
                monedasJugador.AddCoins(cantidadMonedas);

                // Sonido al recoger monedas
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.ReproducirMoneda();
                }

                Debug.Log("Has recogido " + cantidadMonedas + " monedas");
                Destroy(gameObject);
            }
        }
    }
}
