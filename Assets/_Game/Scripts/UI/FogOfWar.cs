using UnityEngine.UI;
using UnityEngine;

public class FogOfWar : MonoBehaviour
{
    public RawImage fogImage;
    public Transform player;
    public float revealRadius = 5f; // map pixel cinsinden
    public float startMapRevealRatio = 20f;

    Texture2D fogTex;
    int texSize = 256;
    public Transform boundsMin;
    public Transform boundsMax;

    public Color color;

    void Start()
    {
        fogTex = new Texture2D(texSize, texSize);
        Color[] pixels = new Color[texSize * texSize];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;

        fogTex.SetPixels(pixels);
        fogTex.Apply();
        fogImage.texture = fogTex;
        RevealCircle(WorldToMapTexCoord(player.position), startMapRevealRatio);
    }

    void Update()
    {
        Vector2 mapPos = WorldToMapTexCoord(player.position);
        RevealCircle(mapPos, revealRadius);
    }

    void RevealCircle(Vector2 center, float radius)
    {
        for (int x = 0; x < texSize; x++)
            for (int y = 0; y < texSize; y++)
            {
                if (Vector2.Distance(new Vector2(x, y), center) < radius)
                    fogTex.SetPixel(x, y, Color.clear);
            }
        fogTex.Apply();
    }

    Vector2 WorldToMapTexCoord(Vector3 worldPos)
    {
        float u = Mathf.InverseLerp(boundsMin.position.x, boundsMax.position.x, worldPos.x);
        float v = Mathf.InverseLerp(boundsMin.position.z, boundsMax.position.z, worldPos.z);
        return new Vector2(u * texSize, v * texSize);
    }
}