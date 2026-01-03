using UnityEngine;
using System.Collections;

public class Grill : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Cookable cookable = other.GetComponent<Cookable>();

        if (cookable != null)
        {
            StartCoroutine(Cook(other.gameObject, cookable));
        }
    }

    IEnumerator Cook(GameObject rawObject, Cookable cookable)
    {
        yield return new WaitForSeconds(cookable.cookTime);

        if (rawObject != null)
        {
            Vector3 pos = rawObject.transform.position;
            Quaternion rot = rawObject.transform.rotation;

            Instantiate(cookable.cookedPrefab, pos, rot);
            Destroy(rawObject);
        }
    }
}
