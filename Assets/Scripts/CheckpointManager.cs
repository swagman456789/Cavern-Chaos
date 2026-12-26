using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager instance;

    private Vector3 currentCheckpoint;

    [System.Obsolete]
    private void Awake()
    {
        instance = this;
        currentCheckpoint = FindObjectOfType<PlayerHealth>().transform.position;
    }

    public void SetCheckpoint(Vector3 position)
    {
        currentCheckpoint = position;
    }

    public Vector3 GetCheckpoint()
    {
        return currentCheckpoint;
    }
}