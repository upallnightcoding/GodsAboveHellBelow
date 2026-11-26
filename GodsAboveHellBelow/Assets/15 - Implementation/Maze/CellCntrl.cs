using UnityEngine;

namespace GodsAboveHellBelow
{
    public class CellCntrl : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private GameObject Wall_North;
        [SerializeField] private GameObject Wall_South;
        [SerializeField] private GameObject Wall_East;
        [SerializeField] private GameObject Wall_West;

        void Start()
        {

        }

        public void SetupWalls(MazeCell mazeCell)
        {
            Wall_North.SetActive(mazeCell.HasNorthWall());
            Wall_South.SetActive(mazeCell.HasSouthWall());
            Wall_East.SetActive(mazeCell.HasEastWall());
            Wall_West.SetActive(mazeCell.HasWestWall());
        }
    }
}
