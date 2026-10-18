using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Setari Miscare si Privire")]
    public float vitezaMiscare = 5f;
    public float sensibilitateMouse = 300f;

    [Header("Referinte")]
    public Transform cameraJucator; // Aici vei atasa camera in Unity

    private float rotatieX = 0f;

    void Start()
    {
        // Ascundem și blocăm cursorul mouse-ului în centrul ecranului
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. ROTATIA DIN MOUSE ---
        // Preluăm input-ul mouse-ului
        float mouseX = Input.GetAxis("Mouse X") * sensibilitateMouse * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilitateMouse * Time.deltaTime;

        // Calculăm rotația camerei pe axa X (sus-jos) și o limităm la 90 de grade 
        // pentru a nu da capul personajului peste cap
        rotatieX -= mouseY;
        rotatieX = Mathf.Clamp(rotatieX, -90f, 90f);

        // Aplicăm rotația pe cameră (sus-jos)
        cameraJucator.localRotation = Quaternion.Euler(rotatieX, 0f, 0f);

        // Rotim întregul corp al capsulei (stânga-dreapta) pe axa Y globală
        transform.Rotate(Vector3.up * mouseX);


        // --- 2. MIȘCAREA DIN TASTE (WASD) ---
        // Preluăm input-ul tastelor (valori între -1 și 1)
        float miscareX = Input.GetAxis("Horizontal"); // A, D
        float miscareZ = Input.GetAxis("Vertical");   // W, S

        // Construim vectorul de mișcare relativ la direcția în care privește jucătorul
        Vector3 directie = transform.right * miscareX + transform.forward * miscareZ;

        // Aplicăm mișcarea, înmulțită cu Time.deltaTime pentru a rula la fel pe orice PC
        transform.position += directie * vitezaMiscare * Time.deltaTime;
    }
}