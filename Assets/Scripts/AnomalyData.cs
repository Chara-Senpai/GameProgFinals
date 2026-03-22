using UnityEngine;

[CreateAssetMenu(fileName = "New Anomaly", menuName = "IERF/Anomaly")]
public class AnomalyData : ScriptableObject
{
    public string anomalyName;
    public Sprite anomalyPicture;
    public string riskLevel; // None, Mid, High, Unknown
    [TextArea(3, 5)] public string description;
    [TextArea(3, 5)] public string solution;
    [TextArea(3, 10)] public string callerDialogue; 
}