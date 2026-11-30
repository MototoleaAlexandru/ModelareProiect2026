using UnityEngine;

public class LovituraCutit : MonoBehaviour
{
    public int damageCutit = 25;

    void OnCollisionEnter(Collision coliziune)
    {
        Debug.Log("Cutitul s-a lovit fizic de: " + coliziune.gameObject.name);

        LogicaInamic inamic = coliziune.gameObject.GetComponent<LogicaInamic>();

        if (inamic != null)
        {
            Debug.Log("Scriptul LogicaInamic a fost detectat pe " + coliziune.gameObject.name + ". Se scade viata.");
            inamic.IaDamage(damageCutit);
        }
        else
        {
            Debug.Log("Obiectul lovit nu are scriptul LogicaInamic atasat.");
        }

        Destroy(gameObject);
    }
}