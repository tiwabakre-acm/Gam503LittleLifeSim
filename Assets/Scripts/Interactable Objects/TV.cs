using UnityEngine;

public class TV : MonoBehaviour, IInteractable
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
        moodType = MoodType.Fun;
        moodIncreaseAmount = 18f;
    }
    public void Interact()
    {
        Debug.Log("Interacting with " + objectName);
    }
     
}
