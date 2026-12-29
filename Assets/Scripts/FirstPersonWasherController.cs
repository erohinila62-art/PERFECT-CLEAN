using UnityEngine;

public class FirstPersonWasherController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private SprayButton sprayButton;
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private float range = 12f;
    [SerializeField] private float mobileLookSensitivity = 0.15f;

    private Vector2 lastTouchPosition;
    private bool trackingTouch;

    private void Update()
    {
        HandleLook();

        bool spraying = sprayButton != null && sprayButton.IsPressed;
        if (spraying) CleanTarget();

        if (waterParticles != null)
        {
            if (spraying && !waterParticles.isPlaying) waterParticles.Play();
            if (!spraying && waterParticles.isPlaying) waterParticles.Stop();
        }
    }

    private void HandleLook()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(1)) lastTouchPosition = Input.mousePosition;
        if (Input.GetMouseButton(1))
        {
            Vector2 current = Input.mousePosition;
            Vector2 delta = current - lastTouchPosition;
            RotateView(delta);
            lastTouchPosition = current;
        }
#else
        if (Input.touchCount == 0) { trackingTouch = false; return; }
        Touch touch = Input.GetTouch(0);
        if (touch.phase == TouchPhase.Began)
        {
            lastTouchPosition = touch.position;
            trackingTouch = true;
        }
        else if (trackingTouch && touch.phase == TouchPhase.Moved)
        {
            RotateView(touch.position - lastTouchPosition);
            lastTouchPosition = touch.position;
        }
#endif
    }

    private void RotateView(Vector2 delta)
    {
        transform.Rotate(Vector3.up, delta.x * mobileLookSensitivity, Space.World);
        if (playerCamera != null)
            playerCamera.transform.localRotation *= Quaternion.Euler(-delta.y * mobileLookSensitivity, 0f, 0f);
    }

    private void CleanTarget()
    {
        if (playerCamera == null) return;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            CleanableSurface surface = hit.collider.GetComponent<CleanableSurface>();
            if (surface != null) surface.ApplyWater(hit.point);
        }
    }
}
