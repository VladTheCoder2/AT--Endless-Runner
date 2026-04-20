using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 1;

    public AudioClip coinSound;
    public float volume = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //play sound at coin position
            AudioSource.PlayClipAtPoint(coinSound, transform.position, volume);

            //add score
            CoinManager.instance.AddCoin(coinValue);

            //destroy coin
            Destroy(gameObject);
        }
    }
}