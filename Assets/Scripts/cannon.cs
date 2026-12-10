using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class cannon : MonoBehaviour
{
    public InputActionReference interactreference;
    public InputActionReference moveinputaccess;
    public GameObject bulletpref;
    public GameObject barpref;
    GameObject bar = null;
    public Vector3 currentrot;
    public float heldforce;
    public float maxforce;
    public float moveinput;

    void Start()
    {
        
    }
    void Update()
    {
        moveinput = moveinputaccess.action.ReadValue<float>();
        currentrot.z -= 100*moveinput * Time.deltaTime;
        transform.localRotation = Quaternion.Euler(currentrot);
        if (interactreference.action.WasPressedThisFrame())
        {
            bar = Instantiate(barpref, transform.position + new Vector3(1, 0, 0), Quaternion.identity);
            bar.transform.parent = gameObject.transform.parent;
            bar.transform.localScale = new Vector3(0.3f, 0, 1);
        }
        if (interactreference.action.IsPressed() && heldforce<maxforce)
        {
            heldforce += 5*Time.deltaTime;
            bar.transform.localScale = new Vector3(0.3f, bar.transform.localScale.y + 0.002f, 1);
        }
        if (interactreference.action.WasReleasedThisFrame())
        {
            for (int i = 0; i < 1; i++)
            {
                GameObject bullet = Instantiate(bulletpref, transform.position, Quaternion.identity);
                bullet.GetComponent<Rigidbody2D>().AddForce(transform.up * heldforce, ForceMode2D.Impulse);
            }
            heldforce = 0;
            Destroy(bar);
        }
    }
}
