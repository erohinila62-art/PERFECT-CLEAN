
using UnityEngine;

public class CleaningTexture : MonoBehaviour
{
    [Header("Cleaning Settings")]
    [SerializeField] private int textureSize = 512;
    [SerializeField] private int brushRadius = 12;

    private Texture2D cleaningMask;
    private Color32[] pixels;
    private Renderer surfaceRenderer;

    private static readonly int CleaningMaskID =
        Shader.PropertyToID("_CleaningMask");

    private void Awake()
    {
        surfaceRenderer = GetComponent<Renderer>();

        if (surfaceRenderer == null)
        {
            Debug.LogError("CleaningTexture: Renderer not found!");
            enabled = false;
            return;
        }

        textureSize = Mathf.Max(32, textureSize);
        brushRadius = Mathf.Clamp(brushRadius, 1, textureSize / 4);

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

        surfaceRenderer.material.SetTexture(
            CleaningMaskID,
            cleaningMask
        );
    }

    public void CleanAt(Vector2 uv)
    {
        if (cleaningMask == null)
            return;

        int centerX = Mathf.RoundToInt(uv.x * (textureSize - 1));
        int centerY = Mathf.RoundToInt(uv.y * (textureSize - 1));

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

    private void OnDestroy()
    {
        if (cleaningMask != null)
            Destroy(cleaningMask);
    }
}
