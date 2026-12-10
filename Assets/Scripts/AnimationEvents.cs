using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public Animator animator;
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
    }
    public void NextState()
    {
        animator.SetInteger("State", animator.GetInteger("State") + 1);
    }
    public void SetState(int desiredstate)
    {
        animator.SetInteger("State", desiredstate);
    }
}
