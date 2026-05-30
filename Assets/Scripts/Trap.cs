using UnityEngine;
using System.Collections;

public class Trap : MonoBehaviour
{
    [SerializeField] private float stunTime = 2f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController3D player = other.GetComponent<PlayerController3D>();

        if (player != null)
        {
            StartCoroutine(StunPlayer(player));
        }
    }

    private IEnumerator StunPlayer(PlayerController3D player)
    {
        player.enabled = false;

        yield return new WaitForSeconds(stunTime);

        player.enabled = true;
    }
}