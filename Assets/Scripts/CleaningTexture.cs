
using UnityEngine;

public class CleaningTexture : MonoBehaviour
{
    [Header("Cleaning Settings")]
    [SerializeField] private int textureSize = 512;
    [SerializeField] private int brushRadius = 12;

    private Texture2D cleaningMask;
    private Color32[] pixels;

    private Renderer surfaceRenderer;

    private void Awake()
    {
        surfaceRenderer = GetComponent<Renderer>();

        cleaningMask = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        cleaningMask.wrapMode = TextureWrapMode.Clamp;
        cleaningMask.filterMode = FilterMode.Bilinear;

        pixels = new Color32[textureSize * textureSize];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(0, 0, 0, 255);

        cleaningMask.SetPixels32(pixels);
        cleaningMask.Apply();

        if (surfaceRenderer != null)
        {
            surfaceRenderer.material.SetTexture(
                "_CleaningMask",
                cleaningMask
            );
        }
    }

    public void CleanAt(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);

        float u = local.x + 0.5f;
        float v = local.z + 0.5f;

        int centerX = Mathf.RoundToInt(u * textureSize);
        int centerY = Mathf.RoundToInt(v * textureSize);

        for (int y = -brushRadius; y <= brushRadius; y++)
        {
            for (int x = -brushRadius; x <= brushRadius; x++)
            {
                if (x * x + y * y > brushRadius * brushRadius)
                    continue;

                int px = centerX + x;
                int py = centerY + y;

                if (px < 0 || px >= textureSize ||
                    py < 0 || py >= textureSize)
                    continue;

                pixels[py * textureSize + px] =
                    new Color32(255, 255, 255, 255);
            }
        }

        cleaningMask.SetPixels32(pixels);
        cleaningMask.Apply();
    }
}
