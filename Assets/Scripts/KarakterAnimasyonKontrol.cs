using UnityEngine;

public class KarakterAnimasyonKontrol : MonoBehaviour
{
    private Animator animator;
    private CharacterController karakterController;

    public float yuruHizi = 2f;
    public float kosuHizi = 5f;
    public float ziplamaGucu = 5f;
    public float gravity = -20f;

    private Vector3 hareketYonu;
    private float dikeyHiz = 0f;
    private bool shiftBasili = false;
    private bool zipladi = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        karakterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        float yatay = Input.GetAxis("Horizontal");
        float dikey = Input.GetAxis("Vertical");

        shiftBasili = Input.GetKey(KeyCode.LeftShift);

        bool isMovingBackward = dikey < 0;
        bool isMoving = Mathf.Abs(yatay) > 0.1f || Mathf.Abs(dikey) > 0.1f;

        animator.SetFloat("Speed", Mathf.Abs(dikey) * (shiftBasili ? 3f : 1f));
        animator.SetFloat("Direction", yatay);
        animator.SetBool("IsMovingBackward", isMovingBackward);

        // Hareket yönü
        Vector3 inputYonu = new Vector3(yatay, 0, dikey).normalized;
        float aktifHiz = shiftBasili ? kosuHizi : yuruHizi;
        Vector3 yatayHareket = transform.TransformDirection(inputYonu) * aktifHiz;

        // Yerçekimi
        if (karakterController.isGrounded)
        {
            if (!zipladi) dikeyHiz = -1f; // yere otursun
            if (Input.GetKeyDown(KeyCode.Space))
            {
                dikeyHiz = ziplamaGucu;
                zipladi = true;
                animator.ResetTrigger("IsJumping"); // tekrar tetikleyebilmesi için
                animator.SetTrigger("IsJumping");
            }
        }
        else
        {
            dikeyHiz += gravity * Time.deltaTime;
        }

        // Yere inince zýplama bayraðýný sýfýrla
        if (karakterController.isGrounded && zipladi && dikeyHiz <= 0)
        {
            zipladi = false;
        }

        // Hareket uygula
        hareketYonu = yatayHareket;
        hareketYonu.y = dikeyHiz;

        karakterController.Move(hareketYonu * Time.deltaTime);
    }
}
