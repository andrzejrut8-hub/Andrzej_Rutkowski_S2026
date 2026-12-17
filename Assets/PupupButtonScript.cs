using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PupupButtonScript : MonoBehaviour
{
    public void OnClick()
    {
        Destroy(transform.parent.gameObject);
    }
}
