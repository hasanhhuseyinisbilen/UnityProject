using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] float bounceForce = 12f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
            if (rb == null) return;

            // Düşüş hızını sıfırla
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            // Yukarı fırlat
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        }
    }
}
