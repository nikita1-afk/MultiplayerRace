using TMPro;
using UnityEngine;

public class Wheel : MonoBehaviour
{
    public WheelCollider[] WCs;
    public float torque = 200;
    public float maxSteerAngle = 30;
    public float maxBrakeTorque = 500;
    public AudioSource skidSound;
    public AudioSource highaccel;
    public Transform Effect;
    public ParticleSystem smoke;
    ParticleSystem[] skidsmoke = new ParticleSystem[4];
    Transform[] Skidtrails = new Transform[4];
    public GameObject[] wheels;
    public GameObject blight;
    public Rigidbody rb;
    public float gearlength = 3;
    public float speed { get { return rb.linearVelocity.magnitude * gearlength; } }
    public float lowpitch = 1;
    public float highpitch = 6;
    public int numgears = 5;
    float rpm;
    int currentgear = 1;
    float currentgearperc;
    public float maxspeed = 200;

    public GameObject playerNamePrefab;
    public Renderer carmesh;

    string[] ainames = {"Adrian","Lee","Penny","Mark"};

    public void TrailEffect(int i)
    {
        if(Skidtrails[i] == null)
        {
            Skidtrails[i] = Instantiate(Effect);
        }
        Skidtrails[i].parent = WCs[i].transform;
        Skidtrails[i].localRotation = Quaternion.Euler(90,0,0);
        Skidtrails[i].localPosition = -Vector3.up * WCs[i].radius;
    }

    public void EndTrail(int i)
    {
        if(Skidtrails[i] == null)return; 
        Transform holder = Skidtrails[i];
        Skidtrails[i] = null;
        holder.parent = null;
        holder.rotation = Quaternion.Euler(90,0,0);
        Destroy(holder.gameObject,0.5f);        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < 4; i++)
        {
            skidsmoke[i] = Instantiate(smoke);
            skidsmoke[i].Stop();
            
        }
        Destroy(smoke,1);
        blight.SetActive(false);

        GameObject playerName = Instantiate(playerNamePrefab);
        playerName.GetComponent<NameUIController>().Target = rb.gameObject.transform;
        if (GetComponent<AIController>().enabled)
        {
            playerName.GetComponent<TextMeshProUGUI>().text = ainames[Random.Range(0,ainames.Length)];
        }
        else
        {
            playerName.GetComponent<NameUIController>().playername.text = "Player Name";
        }
        playerName.GetComponent<NameUIController>().carrand = carmesh;
        
    }

    public void CalcEngineSound()
    {
        float gearperc = (1 / (float) numgears);
        float targetgear = Mathf.InverseLerp(gearperc * currentgear,gearperc * (currentgear + 1),Mathf.Abs(speed/maxspeed));
        currentgearperc = Mathf.Lerp(currentgearperc,targetgear, Time.deltaTime * 5);

        var numGearFactor = currentgear / (float) numgears;
        rpm = Mathf.Lerp(numGearFactor,1,currentgearperc);

        float speedPercentage = Mathf.Abs(speed/maxspeed);
        float upperGeraMax = (1/(float)numgears) * (currentgear + 1);
        float downGearMax = (1/(float) numgears) * currentgear;

        if(currentgear>0 && speedPercentage < downGearMax)
        {
            currentgear--;
        }

        if(speedPercentage>upperGeraMax && (currentgear < (numgears - 1)))
        {
            currentgear++;
        }
        float pitch = Mathf.Lerp(lowpitch,highpitch,rpm);
        highaccel.pitch = Mathf.Min(highpitch,pitch) * 0.25f;
    }

    public void Go(float accel, float steer, float brake)
    {
        accel = Mathf.Clamp(accel, -1, 1);
        steer = Mathf.Clamp(steer, -1, 1) * maxSteerAngle;
        brake = Mathf.Clamp(brake, 0, 1) * maxBrakeTorque;

        if (brake != 0)
        {
            blight.SetActive(true);
        }
        else
        {
            blight.SetActive(false);
        }

        float thrustTorque = 0;
        if(accel < maxspeed)
        {
            thrustTorque = accel * torque;
        }

        for (int i = 0; i < 4; i++)
        {
            WCs[i].motorTorque = thrustTorque;

            if (i < 2)
                WCs[i].steerAngle = steer;
            else
                WCs[i].brakeTorque = brake;

            Quaternion quat;
            Vector3 position;
            WCs[i].GetWorldPose(out position, out quat);
            wheels[i].transform.position = position;
            wheels[i].transform.localRotation = quat;
        }
    }

    public void SkidSound()
    {
        int numsKidding = 0;
        for(int i = 0;i < 4; i++)
        {
            WheelHit wheelHit;
            WCs[i].GetGroundHit(out wheelHit);

            if(Mathf.Abs(wheelHit.forwardSlip) >= 0.7 || Mathf.Abs(wheelHit.sidewaysSlip) >= 0.7)
            {
                numsKidding++;
                if (!skidSound.isPlaying)
                {
                    skidSound.Play();
                }
                TrailEffect(i);
                skidsmoke[i].transform.position = WCs[i].transform.position - WCs[i].transform.up * WCs[i].radius;
                skidsmoke[i].Emit(1);
            }
            else
            {
                EndTrail(i);
            }
        }

        if(numsKidding == 0 && skidSound.isPlaying)
        {
            skidSound.Stop();
        }
    }

    // Update is called once per frame

}
