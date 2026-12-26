using UnityEngine;

public class BombBreakableWall : MonoBehaviour
{
    public GameObject breakEffect; //effect ob wall break (will use to show explosion)

    public void Break()
    {
        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, Quaternion.identity); //runs break effect if there is one
        }

        Destroy(gameObject); //destroy wall
    }
}