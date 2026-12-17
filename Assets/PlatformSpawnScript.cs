using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawnScript : MonoBehaviour
{
    public List<GameObject> Platforms = new List<GameObject>();
    public int count;
    public float gap;
    public float width;
    public List<GameObject> LastPlatforms = new List<GameObject>();
    public Vector2 startPos;
    public float limit;
    void Start()
    {
        startPos = transform.position;
    }
    public IEnumerator SpawnPlatforms(int ammount, bool startbuffer)
    {
        if (startbuffer)
        {
            for (int i = -(count / 2); i < Mathf.RoundToInt(((float)count / 2) + 0.1f); i++)
            {
                LastPlatforms.Add(Instantiate(Platforms[0], startPos + new Vector2(i * gap, 0), Quaternion.identity));
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = -(count / 2); j < Mathf.RoundToInt(((float)count / 2) + 0.1f); j++)
                {
                    Vector2 dir = new Vector2(Random.Range(-width, width), 0);
                    dir.y = Random.Range(2.8f, 3.5f);
                    float distance = Random.Range(0.8f, 1f);
                    LastPlatforms[j + (count / 2)] = Instantiate(Platforms[0], startPos + new Vector2(j * gap, LastPlatforms[j + (count / 2)].transform.position.y - startPos.y) + (dir * distance), Quaternion.identity);
                }
            }
        }
        for(int i = 0; i < ammount; i++)
        {
            for (int j = -(count / 2); j < Mathf.RoundToInt(((float)count / 2) + 0.1f); j++)
            {
                Vector2 dir = new Vector2(Random.Range(-width, width), 0);
                dir.y = Random.Range(2.8f, 3.5f);
                float distance = Random.Range(0.8f, 1f);
                if(dir.y + LastPlatforms[j + (count / 2)].transform.position.y > limit)
                {
                    Debug.Log((distance*dir.y) + LastPlatforms[j + (count / 2)].transform.position.y - startPos.y + " " + limit + " " + i);
                    i = ammount;
                    break;
                }
                LastPlatforms[j+(count/2)] = Instantiate(Platforms[Random.Range((int)0, Platforms.Count)], startPos + new Vector2(j * gap, LastPlatforms[j + (count / 2)].transform.position.y - startPos.y) + (dir * distance), Quaternion.identity);
                yield return new WaitForEndOfFrame();
            }
        }
    }
    public void OutsideSpawn(int ammount, bool buffer)
    {
        StartCoroutine(SpawnPlatforms(ammount, buffer));
    }
}
