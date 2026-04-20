using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public Transform bg1;
    public Transform bg2;
    public float speed = 2f;

    private float bgWidth;

    void Start()
    {
        // get width of one background
        SpriteRenderer sr = bg1.GetComponent<SpriteRenderer>();
        bgWidth = sr.bounds.size.x;
    }

    void Update()
    {
        //move left
        bg1.position += Vector3.left * speed * Time.deltaTime;
        bg2.position += Vector3.left * speed * Time.deltaTime;

        //if bg1 went too far left, move it to the right
        if (bg1.position.x <= -bgWidth)
        {
            bg1.position = new Vector3(bg1.position.x + (bgWidth * 2f), bg1.position.y, bg1.position.z);
        }

        //if bg2 went too far left, move it to the right
        if (bg2.position.x <= -bgWidth)
        {
            bg2.position = new Vector3(bg2.position.x + (bgWidth * 2f), bg2.position.y, bg2.position.z);
        }
    }
}