using UnityEngine;
using UnityEngine.UI;

public class Rgb : MonoBehaviour
{
    Image targetImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        targetImage.color = new Color(Random.Range(0f,1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
    }
}
