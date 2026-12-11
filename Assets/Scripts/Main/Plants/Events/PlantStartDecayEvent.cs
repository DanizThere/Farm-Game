using UnityEngine;

[CreateAssetMenu(fileName = "PlantStartDecayEvent", menuName = "Plant/OnChangeStageEvent/PlantStartDecayEvent")]
public abstract class PlantStartDecayEvent : OnChangeStageEvent
{
    public override void Invoke(Plant plant)
    {
        plant.StartDecay();
    }
}