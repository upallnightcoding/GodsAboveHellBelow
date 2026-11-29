using System.Data;
using Unity.VisualScripting;
using UnityEngine;

public class Framework
{
    private GameObject parent = null;

    private float tileSize = 1.0f;

    public Framework(GameObject parent)
    {
        this.parent = parent;
    }

    public Framework SetTileSize(float tileSize)
    {
        this.tileSize = tileSize;

        return(this);
    }

    public Framework Board(int nTiles, GameObject prefab, Vector3 offset = new Vector3())
    {
        int n = nTiles / 2;

        for (int row = -n; row <= n; row++)
        {
            for (int col = -n; col <= n; col++)
            {
                Vector3 position = new Vector3(col * tileSize, 0.0f, row * tileSize) + offset;

                GameObject go = Object.Instantiate(prefab, parent.transform);
                go.transform.localPosition = position;
            }
        }

        return (this);
    }

    public Framework RenderCol(GameObject prefab, int colStart, int rowStart, int n, float rotation)
    {
        for (int row = rowStart; row > (rowStart - n); row--)
        {
            Vector3 position = new Vector3(colStart * tileSize, 0.0f, row * tileSize);

            GameObject go = Object.Instantiate(prefab, parent.transform);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }

        return (this);
    }

    public Framework Place(GameObject prefab, int col, int row)
    {
        Vector3 position = new Vector3(col * tileSize, 0.0f, row * tileSize);

        GameObject go = Object.Instantiate(prefab, parent.transform);
        go.transform.localPosition = position;

        return(this);
    }

    public Framework RenderRow(GameObject prefab, int colStart, int rowStart, int n, float rotation)
    {
        for (int col = colStart; col < (colStart + n); col++)
        {
            Vector3 position = new Vector3(col * tileSize, 0.0f, rowStart * tileSize);

            GameObject go = Object.Instantiate(prefab, parent.transform);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }

        return (this);
    }

    public GameObject Build()
    {
        return(parent);
    }
}
