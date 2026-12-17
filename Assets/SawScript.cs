using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SawScript : MonoBehaviour
{
    public float speed;
    public bool stop = false;
    void Update()
    {
        if(stop == false)
        {
            transform.position += new Vector3(0, speed * Time.deltaTime, 0);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealthScript>() != null)
        {
            collision.GetComponent<PlayerHealthScript>().TakeDamage(collision.GetComponent<PlayerHealthScript>().maxHp);
        }
    }
}
