using UnityEngine;

[CreateAssetMenu(fileName = "Experience", menuName = "Quests/Exp Reward")]
public class ExperienceReward : QuestReward
{
    public float Value = 100;
    public override void Reward()
    {
        Debug.Log($"increase smth on {Value}");
    }
}
