
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CleanableSurface : MonoBehaviour
{
    [Range(0f, 1f)]
    public float cleanProgress;

    [SerializeField]
    private int gridResolution = 20;

    private bool[,] cleaned;
    private int cleanedCells;
    private Bounds localBounds;

    private void Awake()
    {
        gridResolution = Mathf.Max(1, gridResolution);
        cleaned = new bool[gridResolution, gridResolution];

        MeshFilter meshFilter = GetComponent<MeshFilter>();
        BoxCollider boxCollider = GetComponent<BoxCollider>();

        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            localBounds = meshFilter.sharedMesh.bounds;
        }
        else if (boxCollider != null)
        {
            localBounds = new Bounds(
                boxCollider.center,
                boxCollider.size
            );
        }
        else
        {
            Debug.LogError(
                "CleanableSurface: use MeshFilter or BoxCollider!"
            );

            enabled = false;
        }
    }

    public void ApplyWater(Vector3 worldPoint)
    {
        if (!enabled)
            return;

        Vector3 local =
            transform.InverseTransformPoint(worldPoint);

        if (local.x < localBounds.min.x ||
            local.x > localBounds.max.x ||
            local.z < localBounds.min.z ||
            local.z > localBounds.max.z)
            return;

        float nx = Mathf.InverseLerp(
            localBounds.min.x,
            localBounds.max.x,
            local.x
        );

        float nz = Mathf.InverseLerp(
            localBounds.min.z,
            localBounds.max.z,
            local.z
        );

        int x = Mathf.Clamp(
            Mathf.FloorToInt(nx * gridResolution),
            0, gridResolution - 1
        );

        int y = Mathf.Clamp(
            Mathf.FloorToInt(nz * gridResolution),
            0, gridResolution - 1
        );

        if (cleaned[x, y])
            return;

        cleaned[x, y] = true;
        cleanedCells++;

        cleanProgress =
            (float)cleanedCells /
            (gridResolution * gridResolution);
    }

    public void ResetSurface()
    {
        cleaned = new bool[gridResolution, gridResolution];
        cleanedCells = 0;
        cleanProgress = 0f;
    }
}
