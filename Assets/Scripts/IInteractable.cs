using UnityEngine;

public enum MoodType
{
    Fun,
    Creativity,
    Cleanliness,
    Energy
}

public interface IInteractable
{
    string objectName { get; set; }
    bool isInteractable { get; set; }
    void Interact();
    Vector3 InteractPosition { get; set; }
    MoodType moodType { get; set; }
    float moodIncreaseAmount { get; set; }
}
