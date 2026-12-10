using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CardScript : MonoBehaviour
{
    public bool active = false;
    public Vector2 hitboxx;
    public Vector2 hitboxy;
    public Vector3 mousepos;
    public Animator animator;
    public float scaleref;
    public bool clicked;

    void Awake()
    {
        animator = gameObject.GetComponent<Animator>();
        scaleref = gameObject.transform.localScale.x;
    }
    void Update()
    {
        mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (active && mousepos.x > ((hitboxx.x * scaleref) + gameObject.transform.position.x) && mousepos.x < ((hitboxx.y * scaleref) + gameObject.transform.position.x) && mousepos.y > ((hitboxy.x * scaleref) + gameObject.transform.position.y) && mousepos.y < ((hitboxy.y * scaleref) + gameObject.transform.position.y))
        {
            if (animator.GetInteger("State") == 1)
            {
                animator.SetInteger("State", 2);
            }
            if (InputSystem.actions["Click"].WasPressedThisFrame() && clicked == false)
            {
                clicked = true;
                Onclick();
            }
        }
        else if (animator.GetInteger("State") == 3)
        {
            animator.SetInteger("State", 4);
        }
    }
    public void Flip()
    {
        animator.SetInteger("State", 0);
    }
    public void Onclick()
    {
        active = false;
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = 100;
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<SortingGroup>().sortingOrder = 101;
        }
        animator.SetTrigger("Picked");
        gameObject.transform.parent.GetComponent<CardHolderScript>().Leave();
    }
}
