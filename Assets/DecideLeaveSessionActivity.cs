using UnityEngine;
using UnityEngine.UI;

public class DecideLeaveSessionActivity : MonoBehaviour
{
    public static DecideLeaveSessionActivity instance;
    
    // Update is called once per frame
    void Start()
    {
        instance = this;
    }

    public void ToggleLeaveSessionActivity(bool isOn)
    {
        GetComponent<Button>().interactable = isOn;
    }
}
