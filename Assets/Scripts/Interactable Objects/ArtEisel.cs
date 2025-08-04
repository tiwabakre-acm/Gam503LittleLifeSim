using UnityEngine;

public class ArtEisel : MonoBehaviour, IInteractable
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
        moodIncreaseAmount = 15f;
    }
    public void Interact()
    {
        Debug.Log("Interacting with " + objectName);
    }
     
}
