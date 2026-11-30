using UnityEngine;
using UnityEngine.UI;

public class poopCamTexture : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void switchCam(RenderTexture cam)
    {
        gameObject.SetActive(true);

        RawImage rawImage = GetComponent<RawImage>();

        rawImage.texture = cam;

        Invoke("turnOff", 5f);

    }

    void turnOff()
    {
        gameObject.SetActive(false);
    }
}
