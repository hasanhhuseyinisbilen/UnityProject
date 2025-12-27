using UnityEngine;

public class Level4Trap : MonoBehaviour
{
    [SerializeField] Transform[] thorns;
    [SerializeField] float thornsSpeed = 10f;

    bool thornsMove = false;

    void Update()
    {
        if (!thornsMove) return;

        foreach (Transform thorn in thorns)
        {
            thorn.position += Vector3.up * thornsSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            thornsMove = true;
        }
    }
}
