using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disappearing_Platform : MonoBehaviour
{
    public bool disappearing=false;
    public float disappeartime;
    public void Disappear()
    {
        StartCoroutine(Disappearfr(disappeartime));
    }
    public IEnumerator Disappearfr(float time)
    {
        disappearing = true;
        yield return new WaitForSeconds(time);
        if(gameObject.GetComponentInParent<Passthroughplatform>() != null)
        {
            gameObject.GetComponentInParent<Passthroughplatform>().enabled = false;
        }
        gameObject.GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
