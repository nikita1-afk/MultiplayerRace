using UnityEngine;

public class Antiroll : MonoBehaviour
{
    public float antiroll = 5000;
    public WheelCollider wlf;
    public WheelCollider wrf;
    public WheelCollider wlb;
    public WheelCollider wrb;
    public GameObject CenterOfMass;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = CenterOfMass.transform.localPosition;
    }

    void GroundWheels(WheelCollider wl,WheelCollider wr)
    {
        WheelHit hit;
        float TravelL = 1.0f;
        float TravelR = 1.0f;

        bool groundedleft = wl.GetGroundHit(out hit);
        if (groundedleft)
        {
            TravelL = (-wl.transform.InverseTransformPoint(hit.point).y - wl.radius) / wl.suspensionDistance;
            
        }
        bool groundedright = wr.GetGroundHit(out hit);
        if (groundedright)
        {
            TravelR = (-wr.transform.InverseTransformPoint(hit.point).y - wr.radius) / wr.suspensionDistance;
        }
        float antiRollForce = (TravelL - TravelR) * antiroll;
        if (groundedleft)
        {
            rb.AddForceAtPosition(wl.transform.up * -antiRollForce, wl.transform.position);
        }
        if (groundedright)
        {
            rb.AddForceAtPosition(wr.transform.up * antiRollForce, wr.transform.position);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GroundWheels(wlf,wrf);
        GroundWheels(wlb,wrb);
    }
}
