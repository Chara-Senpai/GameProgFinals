using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AnomalyButton : MonoBehaviour 
{
    public string myAnomalyName; // Set this in the Inspector for each button
    public IERF_Manager manager;

    public void OnClick() 
    {
        manager.SubmitReport(myAnomalyName);
    }
}