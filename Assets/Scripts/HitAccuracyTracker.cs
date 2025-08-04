using TMPro;
using UnityEngine;

public class HitAccuracyTracker : MonoBehaviour
{
    public static HitAccuracyTracker Instance;
    public TMP_Text accuracyText;

    private int totalHits = 0;
    private int maxPossibleScore = 0;
    private int currentScore = 0;

    private void Start()
    {
        if(Instance == null)
            Instance = this;
    }

    public void RegisterHit(string hitType)
    {
        totalHits++;
        maxPossibleScore += 100;

        switch (hitType)
        {
            case "Perfect": currentScore += 100; break;
            case "Great": currentScore += 50; break;
            case "Miss": currentScore += 0; break;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        float acc = maxPossibleScore == 0 ? 100f : (float)currentScore / maxPossibleScore * 100f;
        accuracyText.text = $"Accuracy: {acc:F2}%";
    }
}
