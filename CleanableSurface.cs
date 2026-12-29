using UnityEngine;

public class CleanableSurface : MonoBehaviour
{
    [Range(0f, 1f)] public float cleanProgress;
    [SerializeField] private int gridResolution = 20;
    private bool[,] cleaned;
    private int cleanedCells;

    private void Awake()
    {
        gridResolution = Mathf.Max(1, gridResolution);
        cleaned = new bool[gridResolution, gridResolution];
    }

    public void ApplyWater(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);
        Vector3 scale = GetComponent<Renderer>().bounds.size;
        Vector3 normalized = new Vector3(
            Mathf.InverseLerp(-0.5f, 0.5f, local.x),
            0f,
            Mathf.InverseLerp(-0.5f, 0.5f, local.z));

        int x = Mathf.Clamp(Mathf.FloorToInt(normalized.x * gridResolution), 0, gridResolution - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt(normalized.z * gridResolution), 0, gridResolution - 1);

        if (!cleaned[x, y])
        {
            cleaned[x, y] = true;
            cleanedCells++;
            cleanProgress = (float)cleanedCells / (gridResolution * gridResolution);
        }
    }
}
