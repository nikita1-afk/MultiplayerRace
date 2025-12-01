using UnityEngine;

public class CPManager : MonoBehaviour
{
    public int lap = 0;
    public int cp = -1;
    public int cpcount;
    public float timeEntered = 0;
    int nextcp;
    public GameObject lastcp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] cps = GameObject.FindGameObjectsWithTag("checkpoint");
       cpcount = cps.Length; 
       foreach(GameObject c in cps)
        {
            if(c.name == "0")
            {
                lastcp = c;
                break;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "checkpoint")
        {
            int thiscpnum = int.Parse(other.gameObject.name);
            if(thiscpnum == nextcp)
            {
                lastcp = other.gameObject;
                cp = thiscpnum;
                timeEntered = Time.time;
                if(cp == 0) lap++;

                nextcp++;
                if(nextcp >= cpcount)
                {
                    nextcp = 0;
                }
            }
        }
        
    }
}
