//using System.Numerics;
using System;
using UnityEngine;

namespace GodsAboveHellBelow
{
    public class BaseNorthSouthCntrl : MonoBehaviour
    {
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject planeFloorPrefab;
        [SerializeField] private GameObject roadPrefab;
        [SerializeField] private GameObject[] alleyPrefab;
        [SerializeField] private GameObject[] debris;

        [SerializeField] private float tileSize = 1.0f;

        void Start()
        {
            Modifier roadModifer = new PrefabModifier(roadPrefab);
            Modifier floorModifer = new PrefabModifier(floorPrefab);
            Modifier planeFloorModifer = new PrefabModifier(planeFloorPrefab);

            new Framework(gameObject)
            .SetTileSize(6.0f)
            .SetRotation(roadModifer, 0.0f)
            .CreateRowObject(roadModifer, 7, 0, 3)
            .CreateRowObject(floorModifer, 7, -1, 3)
            .CreateRowObject(planeFloorModifer, 7, 0, 3)
            .CreateRowObject(floorModifer, 7, 1, 3)
            ;
        }
    }
}