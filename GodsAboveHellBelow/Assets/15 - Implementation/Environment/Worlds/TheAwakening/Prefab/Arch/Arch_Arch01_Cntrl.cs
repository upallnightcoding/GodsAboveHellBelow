using UnityEngine;

namespace GodsAboveHellBelow
{
    public class Arch_Arch01_Cntrl : MonoBehaviour
    {
        [SerializeField] private GameObject[] debris;
        [SerializeField] private GameObject[] archs;

        private Modifier debrisModifer = null;
        private Modifier archModifer = null;

        void Start()
        {
            debrisModifer = new MultiPrefabModifier(debris, 0, 0, 3, 3.0f);
            debrisModifer.SetScale(0.5f, 1.0f);
            debrisModifer.SetRotationRange(0.0f, 360.0f);

            archModifer = new MultiPrefabModifier(archs, 0, 0, 1, 0.0f);

            new Framework(gameObject)
            .SetTileSize(6.0f)
            .CreateObject(debrisModifer)
            .CreateObject(archModifer)
            ;
        }
    }
}