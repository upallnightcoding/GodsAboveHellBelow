using UnityEngine;

namespace GodsAboveHellBelow
{
    public class BaseNorthEastCntrl : MonoBehaviour
    {
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject planeFloorPrefab;
        [SerializeField] private GameObject roadPrefab;
        [SerializeField] private GameObject elbowPrefab;
        [SerializeField] private float tileSize = 1.0f;

        void Start()
        {
            Modifier roadModifer = new PrefabModifier(roadPrefab);
            Modifier elbowModifer = new PrefabModifier(elbowPrefab);
            Modifier floorModifer = new PrefabModifier(floorPrefab);
            Modifier planeFloorModifer = new PrefabModifier(planeFloorPrefab);

            new Framework(gameObject)
            .SetTileSize(6.0f)
            .SetRotation(roadModifer, 90.0f)
            .CreateColObject(roadModifer, 3, 1, 0)

            .SetRotation(roadModifer, 0.0f)
            .CreateRowObject(roadModifer, 3, 0, 3)

            .SetPosition(elbowModifer, 0, 0)
            .SetRotation(elbowModifer, 270.0f)
            .CreateObject(elbowModifer)

            .SetRotation(floorModifer, 90.0f)
            .CreateColObject(floorModifer, 2, 2, 1)
            .CreateColObject(floorModifer, 2, 2, -1)

            .SetRotation(floorModifer, 0.0f)
            .CreateRowObject(floorModifer, 2, 1, 3)
            .CreateRowObject(floorModifer, 2, -1, 3)

            .SetPosition(planeFloorModifer, 0, 3)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 0, 2)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 2, 0)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 3, 0)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 1, 1)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, -1, -1)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, -1, 1)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, -1, 0)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 0, -1)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 1, -1)
            .CreateObject(planeFloorModifer)

            .SetPosition(planeFloorModifer, 0, 0)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 0, 1)
            .CreateObject(planeFloorModifer)
            .SetPosition(planeFloorModifer, 1, 0)
            .CreateObject(planeFloorModifer)
            ;
        }
    }
}