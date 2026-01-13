using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.5f;
    private float offset;
    private Material backgroundMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        backgroundMaterial = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    private void Update()
    {
        offset += (scrollSpeed * Time.deltaTime) / 10f;
        backgroundMaterial.SetTextureOffset("_MainTex", new Vector2(offset,0));
    }
}
