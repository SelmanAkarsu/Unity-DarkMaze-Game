using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class OyuncuKontrol : MonoBehaviour
{
    public float hiz = 5f;
    public float yercekimi = -9.81f;
    private CharacterController controller;
    private Vector3 yukHizi;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float yatay = Input.GetAxis("Horizontal");
        float dikey = Input.GetAxis("Vertical");

        Vector3 hareket = new Vector3(yatay, 0f, dikey);
        hareket = transform.TransformDirection(hareket); // yön düzeltmesi
        hareket *= hiz;

        // Yerçekimi uygula
        if (controller.isGrounded)
        {
            yukHizi.y = -1f; // yere basýyorsa aþaðý ittirsin
        }
        else
        {
            yukHizi.y += yercekimi * Time.deltaTime;
        }

        Vector3 toplamHareket = hareket + yukHizi;

        controller.Move(toplamHareket * Time.deltaTime);
    }
}
