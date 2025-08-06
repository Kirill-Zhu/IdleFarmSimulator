using UnityEngine;

public class GrowingGrassState : CurrentGrassState
{
    public override void UpdateState(Grass grass) {
        grass.AddGrassScale();
    }
}
