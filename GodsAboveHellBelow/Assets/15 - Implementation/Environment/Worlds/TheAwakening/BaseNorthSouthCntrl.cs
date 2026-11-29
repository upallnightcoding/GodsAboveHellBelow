//using System.Numerics;
using UnityEngine;

public class BaseNorthSouthCntrl : MonoBehaviour
{
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private float tileSize = 1.0f;

    private Vector3 offset = new Vector3(0.0f, -8.0f, 0.0f);

    void Start()
    {
        new Framework(gameObject)
        .SetTileSize(6.0f)
        .Board(7, floorPrefab, offset)
        .RenderCol(roadPrefab, 0, 3, 7, 0.0f)
        .RenderCol(pillarPrefab, 1, 3, 7, 0.0f)
        .RenderCol(pillarPrefab, -1, 3, 7, 0.0f)
        .Build();
    }

    private void RenderFloor(GameObject parent)
    {
        
    }
}
