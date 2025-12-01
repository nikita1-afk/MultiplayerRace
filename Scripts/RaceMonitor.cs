using System.Collections;
using UnityEngine;

public class RaceMonitor : MonoBehaviour
{
    public GameObject[] countdownitems;
    public static bool racing = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(GameObject item in countdownitems)
        {
            item.SetActive(false);
        }
        StartCoroutine(Playcountitems());
        
    }

    IEnumerator Playcountitems()
    {
        yield return new WaitForSeconds(2);
        foreach(GameObject item in countdownitems)
        {
            item.SetActive(true);
            yield return new WaitForSeconds(1);
            item.SetActive(false);   
        }
        racing = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
