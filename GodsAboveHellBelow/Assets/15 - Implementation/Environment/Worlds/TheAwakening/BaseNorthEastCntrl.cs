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
        new Framework(gameObject)
        .SetTileSize(6.0f)
        .Board(7, floorPrefab, offset)
        .RenderCol(roadPrefab, 0, 3, 3, 0.0f)
        .RenderRow(roadPrefab, 1, 0, 3, 90.0f)
        .Place(elbowPrefab, 0, 0)
        .Build();
    }
}
