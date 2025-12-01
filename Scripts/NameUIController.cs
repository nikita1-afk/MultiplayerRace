using UnityEngine;
using TMPro;

public class NameUIController : MonoBehaviour
{
    public TextMeshProUGUI playername;
    public TextMeshProUGUI LapsandCP;
    CPManager cpmanager;
    public Transform Target;
    CanvasGroup canvasGroup;
    public Renderer carrand;
    int carrego;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        this.transform.SetParent(GameObject.Find("Canvas").GetComponent<Transform>(), false);
        playername = this.GetComponent<TextMeshProUGUI>();
        canvasGroup = GetComponent<CanvasGroup>();
        carrego = Leaderboard.Carreg(playername.text);
    }

    void LateUpdate()
    {
        if(!RaceMonitor.racing) { canvasGroup.alpha = 0; return;}
        if(carrand == null) return;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
        bool carinview = GeometryUtility.TestPlanesAABB(planes,carrand.bounds);
        canvasGroup.alpha = carinview ? 1 : 0;
        this.transform.position = Camera.main.WorldToScreenPoint(Target.position + Vector3.up * 2);

        if(cpmanager == null)
        {
            cpmanager = Target.GetComponent<CPManager>();
        }
        Leaderboard.SetPosition(carrego, cpmanager.lap, cpmanager.cp, cpmanager.timeEntered);
        string position = Leaderboard.GetPosition(carrego);

        LapsandCP.text = position;// + " " + cpmanager.lap + " (" + cpmanager.cp + ")";
    }
}
