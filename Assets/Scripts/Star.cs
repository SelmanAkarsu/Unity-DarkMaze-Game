using UnityEngine;

public class Star : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StarManager.instance.StarCollected();
            Destroy(gameObject);
        }
    }
}
