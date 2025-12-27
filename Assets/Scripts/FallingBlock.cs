using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public Rigidbody2D[] traps;

  private void OnTriggerEnter2D(Collider2D other)
{
    foreach (var rb in traps)
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 10f;
    }
}
}
