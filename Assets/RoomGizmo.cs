using UnityEngine;

public class RoomGizmo : MonoBehaviour //this script just allows me to see the room boundaries in the editor for making levels easier
{
    void OnDrawGizmos()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }
}
