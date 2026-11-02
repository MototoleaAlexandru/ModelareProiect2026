using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Setari Viata")]
    public int viataMaxima = 100;
    public int viataCurenta;
    private bool esteMort = false;

    [Header("Setari Miscare si Privire")]
    public float vitezaMiscare = 5f;
    public float sensibilitateMouse = 300f;

    [Header("Referinte")]
    public Transform cameraJucator;

    private float rotatieX = 0f;

    void Start()
    {
        // Initializam viata la inceputul jocului
        viataCurenta = viataMaxima;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (esteMort) return; // Daca jucatorul e mort, nu se mai misca

        // --- 1. ROTATIA DIN MOUSE ---
        float mouseX = Input.GetAxis("Mouse X") * sensibilitateMouse * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilitateMouse * Time.deltaTime;

        rotatieX -= mouseY;
        rotatieX = Mathf.Clamp(rotatieX, -90f, 90f);

        cameraJucator.localRotation = Quaternion.Euler(rotatieX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // --- 2. MIȘCAREA DIN TASTE (WASD) ---
        float miscareX = Input.GetAxis("Horizontal");
        float miscareZ = Input.GetAxis("Vertical");

        Vector3 directie = transform.right * miscareX + transform.forward * miscareZ;

        // Corectat operatorul * lipsa
        transform.position += directie * vitezaMiscare * Time.deltaTime;
    }

    // Funcția publică apelată de scriptul inamicului
    public void IaDamage(int damagePrimit)
    {
        if (esteMort) return;

        viataCurenta -= damagePrimit;
        Debug.Log("Jucatorul a primit " + damagePrimit + " damage. Viata ramasa: " + viataCurenta);

        if (viataCurenta <= 0)
        {
            Moare();
        }
    }

    void Moare()
    {
        esteMort = true;
        viataCurenta = 0;
        Debug.Log("Jucatorul a murit!");
        // Aici colegii pot adauga ulterior activarea unui ecran de Game Over
    }
}