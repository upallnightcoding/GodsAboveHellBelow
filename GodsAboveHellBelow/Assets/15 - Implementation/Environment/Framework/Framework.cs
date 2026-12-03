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
                modifier.SetColRow(col, row, tileSize);

                CreateObject(null);
            }
        }

        return (this);
    }

    public Framework CreateColObject(Modifier modifier, int count, int startCol, int row)
    {
        for (int i = 0; i < count; i++)
        {
            modifier.SetColRow(startCol + i, row, tileSize);

            CreateObject(modifier);
        }

        return(this);
    }

    public Framework CreateRowObject(Modifier modifier, int count, int col, int startRow)
    {
        for (int i = 0; i < count; i++)
        {
            modifier.SetColRow(col, startRow - i, tileSize);

            CreateObject(modifier);
        }

        return(this);
    }

    public Framework CreateObject(Modifier modifier)
    {
        for (int i = 0; i < modifier.GetCount(); i++)
        {
            GameObject prefab = modifier.GetPrefab();

            if (prefab != null)
            {
                GameObject go = UnityEngine.Object.Instantiate(prefab, parent.transform);
                go.transform.localPosition = modifier.GetPosition();
                go.transform.localRotation = Quaternion.Euler(modifier.GetRotation());
                go.transform.localScale = modifier.GetScale();
            }
        }

        return(this);
    }

    public Framework SetRotation(Modifier modifier, float rotation)
    {
        //modifier.rotation = new Vector3(0.0f, rotation, 0.0f); 
        modifier.SetRotation(rotation);

        return(this);
    }

    public Framework SetPosition(Modifier modifier, int col, int row)
    {
        modifier.SetColRow(col, row, tileSize);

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

public class MultiPrefabModifier : Modifier
{
    public GameObject[] prefab = null;
    public int count = 1;
    public float size = 1.0f;

    public MultiPrefabModifier(
        GameObject[] prefab, 
        int col, 
        int row, 
        int count, 
        float size
    ) 
    {
        this.prefab = prefab;
        this.count = count;
        this.size = size;

        SetColRow(col, row, 6.0f);
    }

    public override Vector3 GetPosition()
    {
        float x = (size > 0.0f) ? UnityEngine.Random.Range(-size, size) : 0.0f;
        float z = (size > 0.0f) ? UnityEngine.Random.Range(-size, size) : 0.0f;

        return(base.GetPosition() + new Vector3(x, 0.0f, z));
    }

    public override int GetCount()
    {
        return(count);
    }

    public override GameObject GetPrefab()
    {

        return(prefab[UnityEngine.Random.Range(0, prefab.Length)]);
    }
}

public class Modifier
{
    private int col = 0;
    private int row = 0;
    private float tileSize = 1.0f;
    //public Vector3 rotation = Vector3.zero;

    private float maxScale = 1.0f, minScale = 1.0f;
    private float minRotation = 0.0f, maxRotation = 0.0f;

    private Vector3 offset = new Vector3(0.0f, 0.0f, 0.0f);

    public System.Func<int, int, float, Vector3, Vector3> positionFunc = GetDefaultPosition;

    public Modifier()
    {
        
    }

    public void SetColRow(int col, int row, float tileSize)
    {
        this.col = col;
        this.row = row;
        this.tileSize = tileSize;
    }

    public void SetOffset(Vector3 offset)
    {
        this.offset = offset;
    }

    public void SetRotation(float rotation)
    {
        this.minRotation = rotation;
        this.maxRotation = rotation;
    }

    public void SetRotationRange(float minRotation, float maxRotation)
    {
        this.minRotation = minRotation;
        this.maxRotation = maxRotation;
    }

    public void SetScale(float minScale, float maxScale)
    {
        this.minScale = minScale;
        this.maxScale = maxScale;
    }

    private static Vector3 GetDefaultPosition(int col, int row, float tileSize, Vector3 offset)
    {
        return(new Vector3(col * tileSize, 0.0f, row * tileSize) + offset);
    }

    public virtual Vector3 GetPosition()
    {
        return(positionFunc(col, row, tileSize, offset));
    }

    public virtual Vector3 GetScale()
    {
        float size = UnityEngine.Random.Range(minScale, maxScale);

        return (new Vector3(size, size, size));
    }

    public virtual Vector3 GetRotation()
    {
        float turn = UnityEngine.Random.Range(minRotation, maxRotation);

        return (new Vector3(0.0f, turn, 0.0f));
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
