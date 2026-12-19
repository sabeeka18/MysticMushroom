using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float speed = 5f;
    public float imageWidth = 25f;
    public float overlap = 0.2f;
    public bool isParent = true;

    public Transform[] backgrounds;

    void Start()
    {
        if (isParent)
        {
            imageWidth = GetComponent<SpriteRenderer>().bounds.size.x - overlap;

            backgrounds = new Transform[3];
            backgrounds[0] = this.transform;

            Parallax frontBG = Instantiate(this, this.transform.parent);
            frontBG.isParent = false;
            frontBG.speed = speed;
            frontBG.transform.position = new Vector2(
                frontBG.transform.position.x + imageWidth,
                frontBG.transform.position.y);
            backgrounds[1] = frontBG.transform;

            Parallax backBG = Instantiate(this, this.transform.parent);
            backBG.isParent = false;
            backBG.speed = speed;
            backBG.transform.position = new Vector2(
                backBG.transform.position.x - imageWidth,
                backBG.transform.position.y);
            backgrounds[2] = backBG.transform;
        }
    }

    private void LateUpdate()
    {
        if (isParent)
        {
            foreach (Transform bg in backgrounds)
            {
                ScrollBG(bg);
            }
        }
    }

    private void ScrollBG(Transform bg)
    {
        bg.Translate(Vector2.left * speed * Time.deltaTime);

        if (bg.transform.position.x < -imageWidth * 1.5f)
        {
            Vector2 pos = new Vector2(
                imageWidth * 1.5f,
                bg.transform.position.y);
            bg.transform.position = pos;
        }
    }
}