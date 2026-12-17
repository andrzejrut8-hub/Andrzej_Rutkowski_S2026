using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rougleike_Manager_Script : MonoBehaviour
{
    public float[] Checkpoints;
    public List<GameObject> borders;
    public List<GameObject> cardHolders;
    public GameObject borderpref;
    public GameObject Player;
    public int currentCheckpoint;
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        for (int i = 0; i < Checkpoints.Length; i++) { 
            borders.Add(Instantiate(borderpref, new Vector3(0, Checkpoints[i], 0), Quaternion.identity));
        }
    }
    void Update()
    {
        if (Player!=null && !borders[currentCheckpoint].GetComponent<Passthroughplatform>().passThrough && currentCheckpoint+1<Checkpoints.Length)
        {
            StartCoroutine(Getcheckpoint(currentCheckpoint));
        }
    }
    public IEnumerator Getcheckpoint(int current)
    {
        if (GameObject.FindWithTag("Player").GetComponent<Playercontrollerscript>().enabled == true)
        {
            GameObject.FindWithTag("Player").GetComponent<Playercontrollerscript>().enabled = false;
            GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>().velocity = new Vector2(0, GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>().velocity.y);
            GameObject.FindWithTag("Saws").GetComponent<SawScript>().stop=true;
            GameObject newcards = Instantiate(cardHolders[currentCheckpoint], GameObject.FindWithTag("Player").transform.position + new Vector3(0, 3.5f,0), Quaternion.identity);
            while (newcards != null)
            {
                yield return new WaitForEndOfFrame();
            }
            GameObject.FindWithTag("Saws").GetComponent<SawScript>().stop = false;
            currentCheckpoint++;
            GameObject.FindWithTag("Player").GetComponent<Playercontrollerscript>().enabled = true;
            foreach (Transform child in transform)
            {
                if (child.GetComponent<PlatformSpawnScript>() != null)
                {
                    PlatformSpawnScript spawner = child.GetComponent<PlatformSpawnScript>();
                    spawner.LastPlatforms.Clear();
                    spawner.limit = Checkpoints[currentCheckpoint];
                    spawner.startPos = borders[currentCheckpoint - 1].transform.position;
                    spawner.OutsideSpawn(500, true);
                    break;
                }
            }
        }
        yield return null;
    }
}
