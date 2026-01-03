using UnityEngine;

public class TrashCan : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only delete objects with Pickable component (so player items aren't affected)
        Pickable pickable = other.GetComponentInParent<Pickable>();
        if (pickable != null)
        {
            Destroy(pickable.gameObject);
        }
    }
}
