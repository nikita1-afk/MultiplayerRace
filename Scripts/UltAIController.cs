using UnityEngine;

public class UltAIController : MonoBehaviour
{
    public Circuit circuit;
    Vector3 target;
    int currentWP = 0;
    float speed = 20;
    float accuracy = 1.0f;
    float rotspeed = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = circuit.waypoints[currentWP].transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float DistanceToTarget = Vector3.Distance(target,transform.position);
        Vector3 dir = target-transform.position;
        //transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime * rotspeed);


        transform.LookAt(target);
        transform.Translate(0,0,speed * Time.deltaTime);

        if (DistanceToTarget < accuracy)
        {
            currentWP++;
            if (currentWP > circuit.waypoints.Length)
            {
                currentWP = 0;
            }
            target = circuit.waypoints[currentWP].transform.position;
        }
    }
}
