using UnityEngine;

public class AIController : MonoBehaviour
{

    public Circuit circuit;
    Wheel w;
    public float SteeringSensetivity = 0.01f;
    public float brakesensetivity = 1.1f;
    Vector3 target;
    Vector3 nexttarget;
    int currentWP = 0;
    float totaldistance;

    GameObject tracker;
    int currentTrackerWP = 0;
    public float lookAhead = 10f;
    float Time4UnStuck = 0;
    CPManager cpm;
    float finishsteer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        w = GetComponent<Wheel>();
        target = circuit.waypoints[currentWP].transform.position;
        nexttarget = circuit.waypoints[currentWP + 1].transform.position;
        totaldistance = Vector3.Distance(target,w.rb.gameObject.transform.position);

        tracker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        DestroyImmediate(tracker.GetComponent<Collider>());
        tracker.GetComponent<MeshRenderer>().enabled = false;
        tracker.transform.position = w.rb.gameObject.transform.position;
        tracker.transform.rotation = w.rb.gameObject.transform.rotation;

        this.gameObject.GetComponent<Ghost>().enabled = false;
        finishsteer = Random.Range(-1,1);
        
    }

    void UnStuck()
    {
        w.rb.gameObject.transform.position = circuit.waypoints[currentTrackerWP].transform.position;
        tracker.transform.position = w.rb.gameObject.transform.position;
    }

    void ProgressiveTracker()
    {
        Debug.DrawLine(w.gameObject.transform.position,tracker.transform.position);

        if (Vector3.Distance(w.rb.gameObject.transform.position, tracker.transform.position) > lookAhead)
        {
            return;
        }

        tracker.transform.LookAt(circuit.waypoints[currentTrackerWP].transform.position);
        tracker.transform.Translate(0, 0, 1.0f);

        if(Vector3.Distance(tracker.transform.position,circuit.waypoints[currentTrackerWP].transform.position) < 1)
        {
            currentTrackerWP++;
            if(currentTrackerWP >= circuit.waypoints.Length)
            {
                currentTrackerWP = 0;
            }
        }
    }

    void ResetLayer()
    {
        w.rb.gameObject.layer = 0;
        this.gameObject.GetComponent<Ghost>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (RaceMonitor.racing)
        {
            if(cpm == null)
            {
                cpm = w.rb.GetComponent<CPManager>();
            }
            if(cpm.lap == RaceMonitor.totallaps + 1)
            {
                
            }

            ProgressiveTracker();
            Vector3 lt;
            float targetAngle;

            if(w.rb.linearVelocity.magnitude > 1)
            {
                Time4UnStuck = Time.time;
            }

            if(Time.time > Time4UnStuck + 4)
            {
                
                w.rb.transform.position = cpm.lastcp.transform.position + Vector3.up * 2;
                w.rb.transform.rotation = cpm.lastcp.transform.rotation;
                tracker.transform.position = cpm.lastcp.transform.position;
                //UnStuck();
                w.rb.gameObject.layer = 8;
                this.gameObject.GetComponent<Ghost>().enabled = true;
                Invoke("ResetLayer",3);
            }


            if(Time.time < w.rb.GetComponent<AvoidDetecter>().avoidTime)
            {
                lt = tracker.transform.right * w.rb.GetComponent<AvoidDetecter>().avoidPath;
            }

            else
            {
                lt = w.rb.gameObject.transform.InverseTransformPoint(tracker.transform.position);
            }

            targetAngle = Mathf.Atan2(lt.x,lt.z) * Mathf.Rad2Deg;

            float steer = Mathf.Clamp(targetAngle * SteeringSensetivity,-1,1) * Mathf.Sign(w.speed);
            float speedfactor = w.speed / w.maxspeed;
            float corner = Mathf.Clamp(Mathf.Abs(targetAngle),0,90);
            float cornerfactor = corner / 90;
            float brake = 0;

            if(corner > 10 && speedfactor > 0.1f)
            {
                brake = Mathf.Lerp(0,1 + speedfactor * brakesensetivity, cornerfactor);
            }
            float accel = 1f;
            if(corner > 20 && speedfactor > 0.2f)
            {
                accel = Mathf.Lerp(0, 1 , 1 - cornerfactor);
            }
            float prevtorq = w.torque;
            if(speedfactor < 0.3f && w.rb.gameObject.transform.forward.y > 0.1)
            {
                w.torque *= 3;
                accel = 1;
                brake = 0;
            }

            w.Go(accel,steer,brake);
            w.SkidSound();
            w.CalcEngineSound();

            w.torque = prevtorq;
        }
        else 
        {
            Time4UnStuck = Time.time;
            return;
    }    }
}
