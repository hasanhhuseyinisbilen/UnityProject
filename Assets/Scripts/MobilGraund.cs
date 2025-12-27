using UnityEngine;

public class MobileGround : MonoBehaviour
{
    [SerializeField] Transform groundLeft;
    [SerializeField] Transform groundRight;
    [SerializeField] float shiftAmount = 5f;

    Vector3 leftStartPos;
    Vector3 rightStartPos;
    bool hasMoved = false;

    void Start()
    {
        leftStartPos = groundLeft.position;
        rightStartPos = groundRight.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasMoved) return;

        if (other.CompareTag("Player"))
        {
            groundLeft.position  = leftStartPos  + Vector3.right * shiftAmount;
            groundRight.position = rightStartPos + Vector3.right * shiftAmount;

            hasMoved = true;
        }
    }
}
