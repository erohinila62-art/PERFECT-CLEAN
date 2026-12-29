
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstPersonWasherController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mobileLookSensitivity = 0.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    [Header("Washing")]
    [SerializeField] private SprayButton sprayButton;
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private float range = 12f;

    private Vector2 lastTouchPosition;
    private bool trackingTouch;
    private int trackedFingerId = -1;
    private float pitch;

    private void Start()
    {
        if (playerCamera != null)
        {
            pitch = playerCamera.transform.localEulerAngles.x;

            if (pitch > 180f)
                pitch -= 360f;
        }
    }

    private void Update()
    {
        HandleLook();

        bool spraying = sprayButton != null &&
                        sprayButton.IsPressed;

        if (spraying)
            CleanTarget();

        if (waterParticles != null)
        {
            if (spraying && !waterParticles.isPlaying)
                waterParticles.Play();

            if (!spraying && waterParticles.isPlaying)
                waterParticles.Stop();
        }
    }

    private void HandleLook()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(1))
            lastTouchPosition = Input.mousePosition;

        if (Input.GetMouseButton(1))
        {
            Vector2 current = Input.mousePosition;
            RotateView(current - lastTouchPosition);
            lastTouchPosition = current;
        }
#else
        if (trackedFingerId == -1)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase != TouchPhase.Began)
                    continue;

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    continue;

                trackedFingerId = touch.fingerId;
                lastTouchPosition = touch.position;
                trackingTouch = true;
                break;
            }
        }

        if (!trackingTouch)
            return;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.fingerId != trackedFingerId)
                continue;

            if (touch.phase == TouchPhase.Moved)
            {
                RotateView(touch.position - lastTouchPosition);
                lastTouchPosition = touch.position;
            }

            if (touch.phase == TouchPhase.Ended ||
                touch.phase == TouchPhase.Canceled)
            {
                trackingTouch = false;
                trackedFingerId = -1;
            }

            break;
        }
#endif
    }

    private void RotateView(Vector2 delta)
    {
        transform.Rotate(
            Vector3.up,
            delta.x * mobileLookSensitivity,
            Space.World
        );

        if (playerCamera != null)
        {
            pitch -= delta.y * mobileLookSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            playerCamera.transform.localRotation =
                Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    
private void CleanTarget()
{
    if (playerCamera == null)
        return;

    Ray ray = new Ray(
        playerCamera.transform.position,
        playerCamera.transform.forward
    );

    if (Physics.Raycast(ray, out RaycastHit hit, range))
    {
        CleanableSurface surface =
            hit.collider.GetComponent<CleanableSurface>();

        if (surface != null)
        {
            surface.ApplyWater(hit.point);

            CleaningTexture texture =
                hit.collider.GetComponent<CleaningTexture>();

            if (texture != null)
                texture.CleanAt(hit.point);
        }
    }
}
