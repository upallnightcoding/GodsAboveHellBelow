using UnityEngine;

namespace GodsAboveHellBelow
{
    public class GeneratedMazeCntrl : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private GameObject mazePrefab = null;

        private MazeGenerator mazeGenerator = null;
        private CellCntrl prevCellCntrl = null;
        private MazeCell prevMazeCell = null;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            mazeGenerator = new MazeGenerator(5, 5);
            MazeObject maze = mazeGenerator.GenerateMaze();
            //mazeGenerator.TraverseMaze(RenderMaze);
            mazeGenerator.TraversePath(RenderPath);
        }

        private void RenderPath(MazeCell mazeCell)
        {
            Vector3 position = new (mazeCell.Col, 0, mazeCell.Row);

            GameObject cell = Instantiate(mazePrefab, position, Quaternion.identity);
            CellCntrl cellCntrl = cell.GetComponent<CellCntrl>();
            cellCntrl.SetupWalls(mazeCell);

            if (prevMazeCell != null)
            {
                prevCellCntrl.SetText(prevMazeCell.GetNextMazeCellDir(mazeCell).ToString());    
            }

            prevCellCntrl = cellCntrl;
            prevMazeCell = mazeCell;
        }

        private void RenderMaze(MazeCell mazeCell)
        {
            Vector3 position = new (mazeCell.Col, 0, mazeCell.Row);

            GameObject cell = Instantiate(mazePrefab, position, Quaternion.identity);
            CellCntrl cellCntrl = cell.GetComponent<CellCntrl>();
            cellCntrl.SetupWalls(mazeCell);
        }
    }
}
