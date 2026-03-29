using UnityEngine;
using UnityEditor.UI;
using TMPro;

public class Cronómetro : MonoBehaviour
{
    [SerializeField] float timeLevel;
    public TextMeshProUGUI timeLevel_txt;

    void Start()
    {
        
    }
    void Update()
    {

        if(timeLevel < 0)
        {
            timeLevel = 0;
        }
        else if(timeLevel > 0)
        {
             timeLevel -= Time.deltaTime; 
        }
            int minutes = Mathf.FloorToInt(timeLevel /60);
            int seconds = Mathf.FloorToInt(timeLevel % 60);
            timeLevel_txt.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
