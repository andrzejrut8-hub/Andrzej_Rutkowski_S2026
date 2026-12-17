using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardHolderScript : MonoBehaviour
{
    public float gap;
    void Start()
    {
        StartCoroutine(Appearfr());
    }
    public void Leave()
    {
        StartCoroutine(Leavefr());
    }
    public IEnumerator Appearfr()
    {
        for (int i = 0; i < 3; i++)
        {
            Transform Child = transform.GetChild(i);
            Child.GetComponent<CardScript>().Flip();
            for (int j = 0; Mathf.Abs(Child.position.x - (((-1 * gap) + (gap * i))+transform.position.x)) > 0.07f; j++)
            {
                Child.position = new Vector3(Child.position.x - Mathf.Abs(Child.position.x - (((-1 * gap) + (gap * i))+transform.position.x)) * 0.14f, transform.position.y, Child.position.z);
                yield return new WaitForSeconds(0.01f);
            }
            Child.position = new Vector3(((-1 * gap) + (gap * i)) + transform.position.x, transform.position.y, Child.position.z);
        }
        for (int i = 0; i < 3; i++)
        {
            Transform Child = transform.GetChild(i);
            Child.GetComponent<CardScript>().active = true;
        }
    }
    public IEnumerator Leavefr()
    {
        for (int i = 0; i < 3; i++)
        {
            Transform Child = transform.GetChild(i);
            Child.GetComponent<CardScript>().active = false;
        }
        for (int i = 0; gameObject.transform.localScale.x >= 0.05f; i++)
        {
            gameObject.transform.localScale -= new Vector3(0.01f * i, 0.01f * i, 0.01f * i);
            yield return new WaitForSeconds(0.01f);
        }
        Destroy(gameObject);
    }
}
