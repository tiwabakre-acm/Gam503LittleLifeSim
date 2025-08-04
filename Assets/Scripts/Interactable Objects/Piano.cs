using UnityEngine;

public class Piano : MonoBehaviour, IInteractable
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
        moodType = MoodType.Creativity;
        moodIncreaseAmount = 20f;
    }
    public void Interact()
    {
        Debug.Log("Interacting with " + objectName);
    }
     
}
