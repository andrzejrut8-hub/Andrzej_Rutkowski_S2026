using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserScript : MonoBehaviour
{
    public float warningTime;
    public float aliveTime;
    void Start()
    {
        StartCoroutine(Warn());
    }
    public IEnumerator Warn()
    {
        yield return new WaitForSeconds(warningTime);
        GetComponent<Collider2D>().enabled = true;
        yield return new WaitForSeconds(aliveTime);
        Destroy(gameObject);
    }
}
