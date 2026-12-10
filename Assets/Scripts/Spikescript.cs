using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spikescript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<PlayerHealthScript>() != null)
        {
            collision.GetComponent<PlayerHealthScript>().TakeDamage(collision.GetComponent<PlayerHealthScript>().maxHp);
        }
    }
}
