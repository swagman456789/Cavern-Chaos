using UnityEngine;
using Unity.Cinemachine;

public class RoomCamera : MonoBehaviour
{
    public CinemachineCamera virtualCamera;

    private RangedEnemy[] rangedEnemies;
    private ChaseEnemy[] chaseEnemies;

    void Start()
    {
        rangedEnemies = GetComponentsInChildren<RangedEnemy>(true);
        chaseEnemies = GetComponentsInChildren<ChaseEnemy>(true);
    }

    [System.Obsolete]
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.CompareTag("Player"))
            {
                RoomCamera[] allRooms = FindObjectsOfType<RoomCamera>(); //sets cameras anew

                foreach (RoomCamera room in allRooms)
                {
                    room.virtualCamera.Priority = 0;
                }

                virtualCamera.Priority = 20;

                SetEnemiesActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            virtualCamera.Priority = 0;
            SetEnemiesActive(false);
        }
    }

    void SetEnemiesActive(bool active)
    {
        foreach (RangedEnemy enemy in rangedEnemies)
        {
            if (enemy != null) enemy.enabled = active;
        }

        foreach (ChaseEnemy enemy in chaseEnemies)
        {
            if (enemy != null) enemy.enabled = active;
        }
    }
}