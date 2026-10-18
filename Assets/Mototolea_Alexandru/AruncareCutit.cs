using UnityEngine;
using System.Collections;

public class AruncareCutit : MonoBehaviour
{
    [Header("Setari Aruncare")]
    public GameObject cutitPrefab;
    public Transform punctDeTragere;
    public float fortaAruncare = 25f;

    // VARIABILĂ NOUĂ: Cât de repede se rotește în aer
    public float fortaRotatie = 100f;

    [Header("Setari Reload & Vizual")]
    public GameObject cutitInMana;
    public float timpReload = 1.5f;

    private bool poateArunca = true;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && poateArunca)
        {
            StartCoroutine(SecventaAruncare());
        }
    }

    IEnumerator SecventaAruncare()
    {
        poateArunca = false;

        if (cutitInMana != null) cutitInMana.SetActive(false);

        GameObject cutitNou = Instantiate(cutitPrefab, punctDeTragere.position, punctDeTragere.rotation);
        Rigidbody rb = cutitNou.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // 1. Îl împingem în față
            rb.AddForce(punctDeTragere.forward * fortaAruncare, ForceMode.Impulse);

            // 2. Îl rotim peste cap (axa X locală - Vector3.right)
            rb.AddRelativeTorque(Vector3.right * fortaRotatie, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(timpReload);

        if (cutitInMana != null) cutitInMana.SetActive(true);
        poateArunca = true;
    }
}