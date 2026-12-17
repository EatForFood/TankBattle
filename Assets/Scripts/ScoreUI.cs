using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI text;

    void Update()
    {
        string s = "";
        foreach (TankController t in FindObjectsOfType<TankController>())
        {
            // Show each player's score (+1 because client IDs start at 0)
            s += "Player " + (t.OwnerClientId + 1) + ": " + t.score.Value + "     ";
            text.text = s;
        }
    }
}
