using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DisplayPlaces : MonoBehaviour
{
    public TextMeshProUGUI first;
    public TextMeshProUGUI second;
    public TextMeshProUGUI third;
    public TextMeshProUGUI fourth;

    void LateUpdate()
    {
        List<string> player = Leaderboard.GetPlaces();
        first.text = player[0];
        second.text = player[1];
        third.text = player[2];
        fourth.text = player[3];
    }
}
