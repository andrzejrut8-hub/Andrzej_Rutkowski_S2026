using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    public float maxHp;
    public float hp;
    void Start()
    {
        hp = maxHp;
    }
    private void Update()
    {
        if (hp<=0)
        {
            GameObject.FindWithTag("MainCamera").transform.GetChild(0).GetComponent<CinemachineVirtualCamera>().Follow = GameObject.FindWithTag("MainCamera").transform;
            GameObject.FindWithTag("MainCamera").transform.GetChild(0).GetComponent<CinemachineCameraOffset>().m_Offset = Vector3.zero;
            Destroy(gameObject);
        }
    }
    public void TakeDamage(float damage)
    {
        hp -= damage;
    }
}
