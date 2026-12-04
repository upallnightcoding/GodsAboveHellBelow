using GodsAboveHellBelow;
using UnityEngine;

public class BaseArenaNorthSouthCntrl : MonoBehaviour
{
    [SerializeField] private GameObject arenaFloorPrefab;
    [SerializeField] private GameObject arenaStepsPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Modifier arenaFloorModifier = new PrefabModifier(arenaFloorPrefab);
        arenaFloorModifier.SetOffset(new Vector3(0.0f, -8.0f, 0.0f));
        arenaFloorModifier.SetRoationStep(90.0f, 4);

        new Framework(gameObject)
       .SetTileSize(6.0f)

       .CreateColObject(arenaFloorModifier, 7, -3, 3)
       .CreateColObject(arenaFloorModifier, 7, -3, 2)
       .CreateColObject(arenaFloorModifier, 7, -3, 1)
       .CreateColObject(arenaFloorModifier, 7, -3, 0)
       .CreateColObject(arenaFloorModifier, 7, -3, -1)
       .CreateColObject(arenaFloorModifier, 7, -3, -2)
       .CreateColObject(arenaFloorModifier, 7, -3, -3)
       ;
    }
}
