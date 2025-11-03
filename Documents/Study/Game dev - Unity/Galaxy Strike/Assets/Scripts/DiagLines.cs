using UnityEngine;
using TMPro;

public class DiagLines : MonoBehaviour
{
    [SerializeField] string[] timelinetextLines;
    [SerializeField] TMP_Text text;

    int currentLineIndex = 0;

    
    public void NextDiagLine()
    {
        currentLineIndex++;
        text.text = timelinetextLines[currentLineIndex];
    }





}
