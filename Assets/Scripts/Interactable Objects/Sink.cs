using UnityEngine;

public class Sink : MonoBehaviour, IInteractable
{
    public string objectName { get; set; }
    public bool isInteractable { get; set; }
    public Vector3 InteractPosition { get; set; }
    public MoodType moodType { get; set; }
    public float moodIncreaseAmount { get; set; }

    void Start()
    {
        objectName = this.gameObject.name;
        isInteractable = true; 
        InteractPosition = GetComponentInChildren<Transform>().position;
        moodType = MoodType.Cleanliness;
        moodIncreaseAmount = 10f;
    }
    public void Interact()
    {
        Debug.Log("Interacting with " + objectName);
    }
     
}

