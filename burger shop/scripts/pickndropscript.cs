using UnityEngine;

public class PickupSystem : MonoBehaviour
{
    [Header("Pickup Settings")]
    public Transform holdPoint;
    public float scrollSpeed = 1.5f;
    public float minHeight = -0.5f;
    public float maxHeight = 1.5f;
    public float pickupRange = 3f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 100f;       // Free rotation
    public float xAxisRotationSpeed = 100f;  // LMB rotation

    private Camera cam;
    private GameObject heldObject;
    private Collider[] playerColliders;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        cam = Camera.main;
        playerColliders = GetComponentsInChildren<Collider>();
    }

    void Update()
    {
        HandleScroll();
        HandlePickupDrop();
        HandleHeldObjectRotation();
        UpdateHeldObjectPosition();
    }

    void HandleScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0f && heldObject != null)
        {
            Vector3 localPos = holdPoint.localPosition;
            localPos.y += scroll * scrollSpeed * Time.deltaTime;
            localPos.y = Mathf.Clamp(localPos.y, minHeight, maxHeight);
            holdPoint.localPosition = localPos;
        }
    }

    void HandlePickupDrop()
    {
        if (Input.GetKeyDown(KeyCode.E) && heldObject == null)
            TryPickup();

        if (Input.GetKeyDown(KeyCode.Q) && heldObject != null)
            Drop();
    }

    void HandleHeldObjectRotation()
    {
        if (heldObject == null) return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Left Mouse Button rotates only around Y-axis
        if (Input.GetMouseButton(0))
        {
            heldObject.transform.Rotate(Vector3.left, mouseX * xAxisRotationSpeed * Time.deltaTime, Space.World);
            return; // skip free rotation while rotating with LMB
        }

        // Free rotation (X + Y)
        rotationY += mouseX * rotationSpeed * Time.deltaTime;
        rotationX -= mouseY * rotationSpeed * Time.deltaTime;
        heldObject.transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }

    void UpdateHeldObjectPosition()
    {
        if (heldObject != null)
        {
            heldObject.transform.position = holdPoint.position;
        }
    }

    void TryPickup()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {
            Pickable pickable = hit.collider.GetComponentInParent<Pickable>();
            if (pickable == null) return;

            heldObject = pickable.gameObject;

            Rigidbody rb = heldObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

                // Ignore collisions with player
                Collider objCollider = heldObject.GetComponent<Collider>();
                foreach (var col in playerColliders)
                    Physics.IgnoreCollision(col, objCollider, true);
            }

            heldObject.transform.SetParent(null);

            // Reset rotation for new object
            rotationX = heldObject.transform.eulerAngles.x;
            rotationY = heldObject.transform.eulerAngles.y;
        }
    }

    void Drop()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;

            // Re-enable collisions with player
            Collider objCollider = heldObject.GetComponent<Collider>();
            foreach (var col in playerColliders)
                Physics.IgnoreCollision(col, objCollider, false);
        }

        heldObject = null;
    }
}
