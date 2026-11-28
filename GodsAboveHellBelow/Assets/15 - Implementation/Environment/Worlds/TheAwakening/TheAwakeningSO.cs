using System;
using System.Collections.Generic;
using UnityEngine;

namespace GodsAboveHellBelow
{
    [CreateAssetMenu(fileName = "TheAwakeningSO", menuName = "Scriptable Objects/TheAwakeningSO")]
    public class TheAwakeningSO : ScriptableObject
    {
        [Header("World Prefabs ...")]
        public GameObject prefabNorthSouth;
        public GameObject prefabNorthEast;
        public GameObject prefabStart;
        public GameObject prefabEnd;

        public float sizePlatform;

        [Serializable]
        public struct PrefabPositionRecord
        {
           public int directionCode;
           public GameObject prefab;
           public float yRotation;
        }

        [SerializeField] private List<PrefabPositionRecord> prefabPositions = new List<PrefabPositionRecord>();

        private Dictionary<int, PrefabPositionRecord> prefabPositionDict = null;

        private void OnEnable()
        {
            LoadMap();
        }

        private void LoadMap()
        {
            prefabPositionDict = new Dictionary<int, PrefabPositionRecord>();

            foreach (var record in prefabPositions)
            {
                prefabPositionDict[record.directionCode] = record;
            }
        }

        public PrefabPositionRecord GetPrefabPosition(int directionCode)
        {
            if (prefabPositionDict.TryGetValue(directionCode, out PrefabPositionRecord record))
            {
                return new PrefabPositionRecord
                {
                    prefab = record.prefab,
                    yRotation = record.yRotation
                };
            }

            return new PrefabPositionRecord();
        }
    }
}
