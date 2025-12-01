using UnityEngine;

public class CPNamesConrtoller : MonoBehaviour
{
    [ExecuteInEditMode]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Transform[] checkpoints = GetComponentsInChildren<Transform>();
        int number = 0;
        foreach(Transform cp in checkpoints)
        {
            if(cp.gameObject != this.gameObject)
            {
                cp.gameObject.name = "" + number;
                number++;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
