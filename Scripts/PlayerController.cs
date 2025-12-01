using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Wheel w;
    float lasttimemoving = 0f;
    Vector3 lastpos;
    Quaternion lastrotation;

    CPManager cpm;

    void ResetLater()
    {
        w.rb.gameObject.layer = 0;
        if(gameObject.GetComponent<Ghost>() == null)
        {
            gameObject.GetComponent<Ghost>().enabled = false;
        }
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        w = GetComponent<Wheel>();
        this.gameObject.GetComponent<Ghost>().enabled = false;
        lastpos = w.rb.gameObject.transform.position; 
        lastrotation = w.rb.gameObject.transform.rotation; 
    }

    [System.Obsolete]
    void Update()
    {
        float a = Input.GetAxis("Vertical");
        float s = Input.GetAxis("Horizontal");
        float b = Input.GetAxis("Jump");

        if(w.rb.velocity.magnitude > 1 || !RaceMonitor.racing)
        {
            lasttimemoving = Time.time;
        }

        RaycastHit hit;
        if(Physics.Raycast(w.rb.gameObject.transform.position, -Vector3.up, out hit, 10))
        {
            if(hit.collider.gameObject.tag == "road")
            {
                lastpos = w.rb.gameObject.transform.position;
                lastrotation = w.rb.gameObject.transform.rotation;
            }
        }

        if(Time.time > lasttimemoving + 4)
        {
            if(cpm == null)
            {
                cpm = w.rb.GetComponent<CPManager>();
            }
            w.rb.gameObject.transform.position = cpm.lastcp.transform.position + Vector3.up * 2;
            w.rb.gameObject.transform.rotation = cpm.lastcp.transform.rotation;
            w.rb.gameObject.layer = 6;
            this.gameObject.GetComponent<Ghost>().enabled = true;
            Invoke("ResetLater",3);
        }

        if(!RaceMonitor.racing) {
            a = 0;
        }
        w.Go(a,s,b);

        w.SkidSound();
        w.CalcEngineSound();
    }
}
