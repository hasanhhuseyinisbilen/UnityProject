using UnityEngine;

public class CollisionsHandle : MonoBehaviour
{
    [SerializeField] ParticleSystem crash;
    [SerializeField] Transform[] traps;
    [SerializeField] Transform[] thorns;

    void Start()
    {
        crash.gameObject.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Transform hitObj = other.collider.transform;

        if (other.collider.CompareTag("Thorn"))
        {
            TriggerCrash();
            return;
        }

        if (other.collider.CompareTag("Traple"))
        {
            foreach (Transform trap in traps)
            {
                if (trap == hitObj)
                {
                    if (transform.position.y < trap.position.y)
                        TriggerCrash();
                    else
                        Debug.Log("Üstten çarpıldı → patlama yok");

                    return;
                }
            }
        }
    }

    void TriggerCrash()
    {
        crash.gameObject.SetActive(true);
        crash.Play();
    }
}
