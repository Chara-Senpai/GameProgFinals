using UnityEngine;
using UnityEngine.UI; // Required for Button/Text
using TMPro; // Use this if you are using TextMeshPro (Recommended)

public class AnomalySelectionUI : MonoBehaviour
{
    public IERF_Manager manager; // Drag your Manager here
    public GameObject buttonPrefab; // A simple UI Button prefab
    public Transform container; // The Content object inside a ScrollView

    void Start()
    {
        GenerateList();
    }

    void GenerateList()
    {
        // Clear old buttons if any exist
        foreach (Transform child in container) { Destroy(child.gameObject); }

        // Create a button for every anomaly in the manager's list
        foreach (AnomalyData data in manager.archive)
        {
            GameObject newBtn = Instantiate(buttonPrefab, container);
            
            // Set the button text to the Anomaly's name
            newBtn.GetComponentInChildren<TMP_Text>().text = data.name;

            // Add the "Click" logic via code so your teammates don't have to manualy link it
            Button btnComponent = newBtn.GetComponent<Button>();
            btnComponent.onClick.AddListener(() => {
                manager.SubmitReport(data.anomalyName);
            });
        }
    }
}