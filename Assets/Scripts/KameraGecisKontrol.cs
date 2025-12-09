using UnityEngine;

public class KameraGecisKontrol : MonoBehaviour
{
    public Transform tpsKonum;
    public Transform fpsKonum;

    private bool fpsModu = false;
    private Transform aktifKonum;

    void Start()
    {
        aktifKonum = tpsKonum; // Baþlangýçta TPS
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            fpsModu = !fpsModu;
            aktifKonum = fpsModu ? fpsKonum : tpsKonum;
        }

        // Kamerayý aktif konuma doðru yumuþak taþý
        transform.position = Vector3.Lerp(transform.position, aktifKonum.position, Time.deltaTime * 5f);
        transform.rotation = Quaternion.Lerp(transform.rotation, aktifKonum.rotation, Time.deltaTime * 5f);
    }
}
