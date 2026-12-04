using UnityEngine;

namespace GodsAboveHellBelow
{
    public class BaseArenaCntrl : MonoBehaviour
    {
        [SerializeField] private GameObject arenaFloorPrefab;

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
}