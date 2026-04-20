using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public float hitCooldown = 1f;
    private bool canBeHit = true;

    public AudioClip hurtSound;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && canBeHit)
        {
            LivesManager.instance.LoseLife();
            StartCoroutine(HitCooldown());
            AudioSource.PlayClipAtPoint(hurtSound,transform.position);
        }
    }

    IEnumerator HitCooldown()
    {
        canBeHit = false;
        yield return new WaitForSeconds(hitCooldown);
        canBeHit = true;
    }
}