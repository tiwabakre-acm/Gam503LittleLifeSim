using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MotivationManager : MonoBehaviour
{
    public Slider[] motivations;
    public TMP_Dropdown motivationsDropdown;
    public TMP_Text[] Motivation_value;

    [SerializeField] private MoodPriorityManager motivationsPriorityManager;

    public void Start()
    { 
        if (motivationsDropdown != null)
        {
            motivationsDropdown.ClearOptions();
            
            string[] priorityModes = System.Enum.GetNames(typeof(MoodPriorityManager.PriorityMode));
            
            var options = new System.Collections.Generic.List<string>();
            foreach (string mode in priorityModes)
            {
                options.Add(mode);
            }
            
            motivationsDropdown.AddOptions(options);
        }
    }
}
