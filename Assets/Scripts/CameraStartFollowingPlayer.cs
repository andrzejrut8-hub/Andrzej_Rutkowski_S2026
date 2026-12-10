using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraStartFollowingPlayer : MonoBehaviour
{
    
    void Start()
    {
        if (GameObject.FindWithTag("Player") != null)
        {
            gameObject.GetComponent<CinemachineVirtualCamera>().Follow = GameObject.FindWithTag("Player").transform;
        }   
    }
}
