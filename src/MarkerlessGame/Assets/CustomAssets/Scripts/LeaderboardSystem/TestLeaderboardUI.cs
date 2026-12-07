using TMPro;
using UnityEngine;

public class TestLeaderboardUI : MonoBehaviour
{
    public TextMeshProUGUI text;
    public LeaderboardManager leaderboard;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        string newText = "";
        LeaderboardData data = leaderboard.GetScores();
        foreach (LeaderboardEntry entry in data.entries)
        {
            newText += (entry.name + ": " + entry.score + "\n");
        }

        text.text = newText;
    }
}
