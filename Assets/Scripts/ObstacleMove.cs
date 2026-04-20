using UnityEngine;

public class ObstacleMove : MonoBehaviour
{
    public float speed = 6f;

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        //destroy when off screen
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}