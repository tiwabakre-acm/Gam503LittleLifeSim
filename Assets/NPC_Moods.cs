using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class NPC_Moods : MonoBehaviour
{
    /*
    public Slider npc_FunMood;
    public Slider npc_EnergyMood;
    public Slider npc_CreativityMood;
    public Slider npc_CleanlinessMood;
    */

    public Slider[] moods;



    public void Start()
    {
        /*
        randomMood(npc_FunMood);
        randomMood(npc_EnergyMood);
        randomMood(npc_CreativityMood);
        randomMood(npc_CleanlinessMood);
        */

        foreach(Slider slider in moods)
        {
            slider.value = RandomMoodValue();
        }


    }

    private void Update()
    {
        DecayMethod();
    }

    private float RandomMoodValue()
    {
        float randomValueNumber;
        randomValueNumber = Random.Range(30, 100);

        return randomValueNumber;
    }

    private float MoodDecay(float decayRate)
    {
        float rateOfDecay;

        rateOfDecay = Time.deltaTime * decayRate;
        return rateOfDecay;

    }

    private void DecayMethod()
    {
        moods[0].value -= MoodDecay(0.2f);
        moods[1].value -= MoodDecay(0.2f);
        moods[2].value -= MoodDecay(0.2f);
        moods[3].value -= MoodDecay(0.2f);

    }

    public void IncreaseMood(MoodType moodType, float amount)
    {
        int moodIndex = (int)moodType;
        if (moodIndex >= 0 && moodIndex < moods.Length)
        {
            moods[moodIndex].value += amount;
            // Clamp the value to stay within slider bounds (0-100)
            moods[moodIndex].value = Mathf.Clamp(moods[moodIndex].value, 0f, 100f);
        }
    }

    public float GetMoodValue(MoodType moodType)
    {
        int moodIndex = (int)moodType;
        if (moodIndex >= 0 && moodIndex < moods.Length)
        {
            return moods[moodIndex].value;
        }
        return 50f; // Default value if mood not found
    }



}
