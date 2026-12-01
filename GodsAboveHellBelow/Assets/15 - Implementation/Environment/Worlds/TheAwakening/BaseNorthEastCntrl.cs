using UnityEngine;

public class BaseNorthEastCntrl : MonoBehaviour
{
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject elbowPrefab;
    [SerializeField] private float tileSize = 1.0f;

    private Vector3 offset = new Vector3(0.0f, -8.0f, 0.0f);

    void Start()
    {
        Modifier roadModifer = new PrefabModifier(roadPrefab);
        Modifier elbowModifer = new PrefabModifier(elbowPrefab);
        Modifier floorModifer = new PrefabModifier(floorPrefab);

        new Framework(gameObject)
        .SetTileSize(6.0f)
        .SetRotation(roadModifer, 90.0f)
        .CreateColObject(roadModifer, 3, 1, 0)
        .SetRotation(roadModifer, 0.0f)
        .CreateRowObject(roadModifer, 3, 0, 3)
        .SetPosition(elbowModifer, 0, 0)
        .SetRotation(elbowModifer, 270.0f)
        .CreateObject(elbowModifer)
        .CreateColObject(floorModifer, 5, -1, 1)
        .CreateColObject(floorModifer, 5, -1, 0)
        .CreateColObject(floorModifer, 5, -1, -1)
        .CreateColObject(floorModifer, 3, -1, 3)
        .CreateColObject(floorModifer, 3, -1, 2)
        ;
    }
}
