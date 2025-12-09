using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Oyuncuya çarpýnca çalýþsýn
        if (other.CompareTag("Player"))
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentIndex + 1;

            // Sahne var mý kontrolü
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("Bir sonraki sahne bulunamadý! Muhtemelen son sahnedesiniz.");
            }
        }
    }
}
