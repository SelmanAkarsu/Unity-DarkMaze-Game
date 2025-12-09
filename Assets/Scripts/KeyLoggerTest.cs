using UnityEngine;

public class KeyLoggerTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("TEST: P tuþuna basýldý");
        }
    }
}
