using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moving_wall_script : MonoBehaviour
{
    public float Startheight;
    public GameObject Player;
    void Start()
    {
        Startheight = transform.position.y;
        Player = GameObject.FindWithTag("Player");
    }
    void Update()
    {
        if(Player != null && Player.transform.position.y + Startheight > transform.localScale.y-4)
        {
            transform.localScale = new Vector3(transform.localScale.x, Player.transform.position.y+4 + Startheight, transform.localScale.z);
        }
    }
}
