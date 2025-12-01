using UnityEngine;

public class AvoidDetecter : MonoBehaviour
{
    public float avoidPath = 0;
    public float avoidTime = 0;
    public float wanderDistance = 4;
    public float avoidLength = 1;

    void OnCollisionExit(Collision col)
    {
        if(col.gameObject.tag != "car") return;
        avoidTime = 0;

    }

    void OnCollisionStay(Collision collision)
    {
        if(collision.gameObject.tag != "car") return;

        Rigidbody othrcar = collision.rigidbody;
        avoidTime = Time.time + avoidLength;
        Vector3 othercarlocaltarget = transform.InverseTransformPoint(othrcar.gameObject.transform.position);
        float othercarangle = Mathf.Atan2(othercarlocaltarget.x,othercarlocaltarget.y);
        avoidPath = wanderDistance * -Mathf.Sign(othercarangle);
    }
}
