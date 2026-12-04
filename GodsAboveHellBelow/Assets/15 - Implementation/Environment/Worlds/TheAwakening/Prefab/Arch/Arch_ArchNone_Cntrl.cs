using UnityEngine;

namespace GodsAboveHellBelow
{
    public class Arch_ArchNone_Cntrl : MonoBehaviour
    {
        [SerializeField] private GameObject[] debris;

        private Modifier debrisModifer = null;

        void Start()
        {
            debrisModifer = new MultiPrefabModifier(debris, 0, 0, 7, 3.0f);
            debrisModifer.SetScale(0.5f, 1.0f);
            debrisModifer.SetRotationRange(0.0f, 360.0f);

            new Framework(gameObject)
            .SetTileSize(6.0f)
            .CreateObject(debrisModifer)
            ;
        }
    }
}
