using UnityEngine;

public class SawMove : MonoBehaviour
{
    [SerializeField] GameObject[] saws;
    [SerializeField] float sawSpeed = 2f;
    [SerializeField] float moveDistance = 1.5f;

    Vector3[] startPositions;

    void Start()
    {
        startPositions = new Vector3[saws.Length];

        for (int i = 0; i < saws.Length; i++)
        {
            startPositions[i] = saws[i].transform.position;
        }
    }

    void Update()
    {
        for (int i = 0; i < saws.Length; i++)
        {
            float offset = Mathf.Sin(Time.time * sawSpeed) * moveDistance;
            saws[i].transform.position = startPositions[i] + Vector3.up * offset;
        }
    }
}
