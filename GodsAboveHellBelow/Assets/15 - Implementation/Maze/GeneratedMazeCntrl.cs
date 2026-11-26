using UnityEngine;

namespace GodsAboveHellBelow
{
    public class GeneratedMazeCntrl : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private GameObject mazePrefab = null;

        private MazeGenerator mazeGenerator = null;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            mazeGenerator = new MazeGenerator(10, 10);
            MazeObject maze = mazeGenerator.GenerateMaze();
            mazeGenerator.TraverseMaze(PrintIt);
        }

        private void PrintIt(MazeCell mazeCell)
        {
            Vector3 position = new Vector3(mazeCell.Col, 0, mazeCell.Row);

            GameObject cell = Instantiate(mazePrefab, position, Quaternion.identity);
            CellCntrl cellController = cell.GetComponent<CellCntrl>();
            cellController.SetupWalls(mazeCell);
        }
    }
}
