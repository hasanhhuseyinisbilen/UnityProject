using UnityEngine;

public class ThornTrigger : MonoBehaviour
{
    [SerializeField] GameObject thorns;

    SpriteRenderer sr;
    BoxCollider2D boxCol;

    void Awake()
    {
        sr = thorns.GetComponent<SpriteRenderer>();
        boxCol = thorns.GetComponent<BoxCollider2D>();

        sr.enabled = false;
        boxCol.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sr.enabled = true;
            boxCol.enabled = true;
        }
    }
}
