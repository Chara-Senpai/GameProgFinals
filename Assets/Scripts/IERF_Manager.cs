using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class IERF_Manager : MonoBehaviour
{
    public List<AnomalyData> archive; // All known monsters
    public TextMeshProUGUI monitorText; // The PC Screen
    public TextMeshProUGUI walletUI;
    public Image monitorDisplay; // For showing the anomaly picture
    public Sprite standbyLogo;
    
    private int dailyCorrect = 0;
    private int dailyTotal = 0;
    private int currentMoney = 0;
    private AnomalyData currentCallerTarget;

    void Start()
    {
        // Start the day with the Manager's Email/Tutorial logic
        UpdateWallet(0); 
        StartNewCall();
    }

    public void StartNewCall()
    {
        if (dailyTotal >= 4) { 
            EndDay(); 
            return; 
        }

        // Pick a random anomaly for the caller
        currentCallerTarget = archive[Random.Range(0, archive.Count)];
        monitorText.text = "INCOMING TRANSCRIPTION:\n" + currentCallerTarget.callerDialogue;
    }

    public void SubmitReport(string playerChoice)
    {
        dailyTotal++;
        if (playerChoice == currentCallerTarget.anomalyName)
        {
            dailyCorrect++;
            Debug.Log("Client Survived.");
        }
        else
        {
            Debug.Log("Client Lost.");
        }

        StartNewCall();
    }

    void EndDay()
    {
        // Calculate Pay: $300 base, minus penalties for deaths
        int earnings = dailyCorrect * 75; // $300 max for 4 correct calls
        currentMoney += earnings;
        
        monitorText.text = $"SHIFT SUMMARY\nAccuracy: {dailyCorrect}/4\nEarned: ${earnings}";
        UpdateWallet(0);

        // Check Rent Condition
        if (currentMoney >= 300) {
            currentMoney -= 300;
            monitorText.text += "\n\nRent Paid. You survived another day.";
        } else {
            monitorText.text += "\n\nINSUFFICIENT FUNDS. SUSAN HAS EVICTED YOU.";
            // Trigger GameOver Logic
        }

        monitorDisplay.sprite = standbyLogo;
    }

    void UpdateWallet(int amount) {
        walletUI.text = "Funds: $" + currentMoney;
    }
}