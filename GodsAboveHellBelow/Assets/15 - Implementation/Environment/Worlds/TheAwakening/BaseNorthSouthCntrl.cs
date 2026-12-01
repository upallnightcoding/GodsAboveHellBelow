//using System.Numerics;
using System;
using UnityEngine;

public class BaseNorthSouthCntrl : MonoBehaviour
{
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject[] alleyPrefab;
    [SerializeField] private float tileSize = 1.0f;
    [SerializeField] private GameObject[] debris;

    void Start()
    {
        Modifier roadModifer = new PrefabModifier(roadPrefab);
        Modifier floorModifer = new PrefabModifier(floorPrefab);

        new Framework(gameObject)
        .SetTileSize(6.0f)
        .SetRotation(roadModifer, 0.0f)
        .CreateRowObject(roadModifer, 7, 0, 3)
        .CreateRowObject(floorModifer, 7, -1, 3)
        .CreateRowObject(floorModifer, 7, 0, 3)
        .CreateRowObject(floorModifer, 7, 1, 3)
        ;
    }
}
