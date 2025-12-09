using UnityEngine;

public class KameraKontrol : MonoBehaviour
{
    public float mouseHassasiyet = 100f;
    public Transform oyuncu; // Oyuncunun kapsül objesi

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Mouse'u kilitler
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseHassasiyet * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseHassasiyet * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Yukarý-aþaðý dönüþü sýnýrla

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        oyuncu.Rotate(Vector3.up * mouseX);
    }

    // Hem ana menü hem pause menü slider'larý bu fonksiyonu çaðýrabilir
    public void SetMouseHassasiyet(float yeniHassasiyet)
    {
        mouseHassasiyet = yeniHassasiyet;
        Debug.Log("Mouse hassasiyeti güncellendi: " + yeniHassasiyet);
    }
}
