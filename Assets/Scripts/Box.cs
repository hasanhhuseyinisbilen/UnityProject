using UnityEngine;
using System.Collections;

public class BoxTrigger : MonoBehaviour
{
    [SerializeField] SpriteRenderer boxSprite;
    [SerializeField] BoxCollider2D boxCollider;

    [Header("Optional (Other Levels Can Be Empty)")]
    [SerializeField] SpriteRenderer[] explodingBoxes;
    [SerializeField] BoxCollider2D[] explodingBoxCols;

    [SerializeField] float delay = 2f;

    bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(ActivateBoxAfterDelay());
        }
    }

    IEnumerator ActivateBoxAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        // Normal kutu her levelde yok olur
        if (boxSprite != null)
            boxSprite.enabled = false;

        if (boxCollider != null)
            boxCollider.enabled = false;

        // Dikenli kutular (atanmış olanlar) aktif olur
        if (explodingBoxes != null)
        {
            foreach (SpriteRenderer sr in explodingBoxes)
            {
                if (sr != null)
                    sr.enabled = true;
            }
        }

        if (explodingBoxCols != null)
        {
            foreach (BoxCollider2D col in explodingBoxCols)
            {
                if (col != null)
                    col.enabled = true;
            }
        }
    }
}
