using System;
//using System.Data;
//using System.Linq;
//using Unity.VisualScripting;
using UnityEngine;

public class Framework
{
    private GameObject parent = null;

    private float sealevel = 0.0f;

    private float tileSize = 1.0f;

    private Modifier modifier = new Modifier();

    public Framework(GameObject parent)
    {
        this.parent = parent;
    }

    public Framework SetTileSize(float tileSize)
    {
        this.tileSize = tileSize;

        return(this);
    }

    public Framework CreateBoard(int nTiles)
    {
        int n = nTiles / 2;

        for (int row = -n; row <= n; row++)
        {
            for (int col = -n; col <= n; col++)
            {
                modifier.SetPosition(col, row, tileSize);

                CreateObject(null);
            }
        }

        return (this);
    }

    public Framework CreateColObject(Modifier modifier, int count, int startCol, int row)
    {
        for (int i = 0; i < count; i++)
        {
            modifier.SetPosition(startCol + i, row, tileSize);

            CreateObject(modifier);
        }

        return(this);
    }

    public Framework CreateRowObject(Modifier modifier, int count, int col, int startRow)
    {
        for (int i = 0; i < count; i++)
        {
            modifier.SetPosition(col, startRow - i, tileSize);

            CreateObject(modifier);
        }

        return(this);
    }

    public Framework CreateObject(Modifier modifier)
    {
        for (int i = 0; i < modifier.GetCount(); i++)
        {
            GameObject go = UnityEngine.Object.Instantiate(modifier.GetPrefab(), parent.transform);
            go.transform.localPosition = modifier.GetPosition();
            go.transform.localRotation = Quaternion.Euler(modifier.GetRotation());
            go.transform.localScale = modifier.GetScale();
        }

        return(this);
    }

    public Framework SetRotation(Modifier modifier, float rotation)
    {
        modifier.rotation = new Vector3(0.0f, rotation, 0.0f);  

        return(this);
    }

    public Framework SetPosition(Modifier modifier, int col, int row)
    {
        modifier.SetPosition(col, row, tileSize);

        return(this);
    }
}

public class PrefabModifier : Modifier
{
    private GameObject prefab = null;

    public PrefabModifier(GameObject prefab)
    {
        this.prefab = prefab;
    }

    public override GameObject GetPrefab()
    {
        return(prefab);
    }
}

public class Modifier
{
    private int col = 0;
    private int row = 0;
    private float tileSize = 1.0f;
    public Vector3 rotation = Vector3.zero;

    public System.Func<int, int, float, Vector3> positionFunc = GetDefaultPosition;

    public Modifier()
    {
        
    }

    public void SetPosition(int col, int row, float tileSize)
    {
        this.col = col;
        this.row = row;
        this.tileSize = tileSize;
    }

    private static Vector3 GetDefaultPosition(int col, int row, float tileSize)
    {
        return(new Vector3(col * tileSize, 0.0f, row * tileSize));
    }

    public virtual Vector3 GetPosition()
    {
        return(positionFunc(col, row, tileSize));
    }

    public virtual Vector3 GetScale()
    {
        return(Vector3.one);
    }

    public virtual Vector3 GetRotation()
    {
        return(rotation);
    }


    public virtual int GetCount()
    {
        return(1);
    }

    public virtual GameObject GetPrefab()
    {
        return(null);
    }
}
