using UnityEngine;

public class MobilTrap : MonoBehaviour
{
    [SerializeField] Transform thornsPosition;
    [SerializeField] GameObject Thorns;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float deadZone = -10f;

    SpriteRenderer sr;
    bool canMove = false;

    void Start()
    {
        sr = Thorns.GetComponent<SpriteRenderer>();
        sr.enabled = false;
    }

    void Update()
    {
        if (!canMove) return;

        thornsPosition.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (thornsPosition.position.x <= deadZone)
        {
            Thorns.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sr.enabled = true;
            canMove = true;
        }
    }
}
