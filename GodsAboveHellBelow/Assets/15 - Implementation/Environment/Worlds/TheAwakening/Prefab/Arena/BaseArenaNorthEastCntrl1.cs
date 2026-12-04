using GodsAboveHellBelow;
using UnityEngine;

public class BaseArenaNorthEastCntrl : MonoBehaviour
{
    [SerializeField] private GameObject arenaFloorPrefab;
    [SerializeField] private GameObject arenaStepsPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Modifier arenaFloorModifier = new PrefabModifier(arenaFloorPrefab);
        arenaFloorModifier.SetOffset(new Vector3(0.0f, 0.0f, 0.0f));
        arenaFloorModifier.SetRoationStep(90.0f, 4);

        Modifier arenaStepsModifier = new PrefabModifier(arenaStepsPrefab);

        new Framework(gameObject)
       .SetTileSize(6.0f)

       .CreateRowObject(arenaFloorModifier, 7, -3, 3)
       .CreateRowObject(arenaFloorModifier, 7, -2, 3)
       .CreateRowObject(arenaFloorModifier, 7, -1, 3)
       .CreateRowObject(arenaFloorModifier, 6, 0, 2)

       .SetPosition(arenaStepsModifier, 0, 3)
       .SetRotation(arenaStepsModifier, -90.0f)
       .CreateObject(arenaStepsModifier)

       .SetPosition(arenaStepsModifier, 3, 0)
       .SetRotation(arenaStepsModifier, 0.0f)
       .CreateObject(arenaStepsModifier)

       .CreateRowObject(arenaFloorModifier, 7, 1, 3)
       .CreateRowObject(arenaFloorModifier, 7, 2, 3)
       .CreateRowObject(arenaFloorModifier, 3, 3, 3)
       .CreateRowObject(arenaFloorModifier, 3, 3, -1)
       //.CreateRowObject(arenaFloorModifier, 7, 3, 3)
       ;
    }
}
