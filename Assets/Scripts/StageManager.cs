using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEditor.Rendering;


public class StageManager : MonoBehaviour
{
    [SerializeField] TextAsset[] stageFiles;
    [SerializeField] GameObject[] prefabs;
    private PlayerManager playerManager;
    float tileSize;
    private Dictionary<GameObject, Vector2Int> moveObjPositionOnStage = new Dictionary<GameObject, Vector2Int>();
    public int Blocks;
    public Transform Stage;
    int currentStage = 3;


    public void Reset()
    {
        StartCoroutine(ResetCroutine());
    }

    public void nextStage()
    {
        if (currentStage < stageFiles.Length - 1)
        {
            currentStage += 1;
        }
        else
        {
            currentStage = 0;
        }
        StartCoroutine(ResetCroutine());
    }

    IEnumerator ResetCroutine()
    {   
        foreach(Transform obj in Stage)
        {
            Destroy(obj.gameObject);
        }
        yield return null;
        moveObjPositionOnStage = new Dictionary<GameObject, Vector2Int>();

        LoadStageData();
        CreateStage();
    }

    public PlayerManager GetPlayerManager()
    {
        return playerManager;
    }

    public Vector2Int GetObjPosition(GameObject obj)
    {
        return moveObjPositionOnStage[obj];
    }

    public void SetObjPositionOnStage(GameObject obj, Vector2Int pos)
    {
        moveObjPositionOnStage[obj] = pos;
    }

    public enum STAGE_TYPE
    {
        WALL,
        GROUND,
        GOAL,
        BLOCK,
        PLAYER,
        PLAYER_ON_GOAL
    }
    STAGE_TYPE[,] stageTable;

    public void LoadStageData()
    {
        string[] lines = stageFiles[currentStage].text.Split(new[] { '\n', '\r' });
        int rows = lines.Length;
        int columns = lines[0].Split(new[] { ',' }).Length;
        stageTable = new STAGE_TYPE[rows, columns];

        for (int y = 0; y < rows; y++)
        {
            string[] values = lines[y].Split(new[] { ',' });
            for (int x = 0; x < columns; x++)
            {
                stageTable[y, x] = (STAGE_TYPE)int.Parse(values[x]);
            }
        }
    }

    public void CreateStage()
    {
        Blocks = 0;
        tileSize = prefabs[0].GetComponent<SpriteRenderer>().bounds.size.x;

        for (int y = 0; y < stageTable.GetLength(0); y++)
        {
            for (int x = 0; x < stageTable.GetLength(1); x++)
            {
                Vector2Int position = new Vector2Int(x, y);
                
                STAGE_TYPE groundStageType = STAGE_TYPE.GROUND;
                GameObject groundObj = Instantiate(prefabs[(int)groundStageType], Stage);
                groundObj.transform.position = GetScreenPositionFromTileTable(position);
                
                STAGE_TYPE stageType = stageTable[y, x];
                GameObject obj = Instantiate(prefabs[(int)stageType], Stage);
                obj.name = $"{x},{y}";
                obj.transform.position = GetScreenPositionFromTileTable(position);
                if(stageType == STAGE_TYPE.PLAYER)
                {
                    playerManager = obj.GetComponent<PlayerManager>();

                    moveObjPositionOnStage.Add(obj, position);
                }
                if(stageType == STAGE_TYPE.BLOCK)
                {
                    moveObjPositionOnStage.Add(obj, position);
                    Blocks += 1;
                }
                if(stageType == STAGE_TYPE.GOAL)    
                {
                    moveObjPositionOnStage.Add(obj, position);
                }
            }
        }
    }

    public Vector2 GetScreenPositionFromTileTable(Vector2Int position)
    {
        return new Vector2(position.x * tileSize, position.y * tileSize);
    }

    public bool IsWall(Vector2Int position)
    {
        STAGE_TYPE stageType = stageTable[position.y, position.x];
        return stageType == STAGE_TYPE.WALL;
    }
    public bool IsBlock(Vector2Int position)
    {
        STAGE_TYPE stageType = stageTable[position.y, position.x];
        return stageType == STAGE_TYPE.BLOCK;
    }
    public bool IsGOAL(Vector2Int position)
    {
        STAGE_TYPE stageType = stageTable[position.y, position.x];
        return stageType == STAGE_TYPE.GOAL;
    }

    public GameObject GetObjectByPosition(Vector2Int position)
    {
        foreach(var ObjPosition in moveObjPositionOnStage)
        {
            if(ObjPosition.Value == position)
            {
                return ObjPosition.Key;
            }
        }
        return null;
    }

    public void UpdateObjectPosition(Vector2Int nowPosition, Vector2Int nextPosition, STAGE_TYPE stageType)
    {
        GameObject targetBlock = GetObjectByPosition(nowPosition);
        targetBlock.transform.position = GetScreenPositionFromTileTable(nextPosition);
        moveObjPositionOnStage[targetBlock] = nextPosition;

        stageTable[nextPosition.y, nextPosition.x] = stageType;
    }

    public void UpdateStageTableForPlayer(Vector2Int nowPosition, Vector2Int nextPosition)
    {
        if(stageTable[nowPosition.y, nowPosition.x] == STAGE_TYPE.PLAYER_ON_GOAL)
        {
            stageTable[nowPosition.y, nowPosition.x] = STAGE_TYPE.GOAL;
        }
        else
        {
            stageTable[nowPosition.y, nowPosition.x] = STAGE_TYPE.GROUND;
        }
        if(stageTable[nextPosition.y, nextPosition.x] == STAGE_TYPE.GOAL)
        {
            stageTable[nextPosition.y, nextPosition.x] = STAGE_TYPE.PLAYER_ON_GOAL;
        }
        else
        {
            stageTable[nextPosition.y, nextPosition.x] = STAGE_TYPE.PLAYER;
        }
    }

    public void DestroyGoaledBlock(Vector2Int nowPosition)
    {
        GameObject obj = GetObjectByPosition(nowPosition);
        moveObjPositionOnStage.Remove(obj);
        Debug.Log($"BLOCK{obj},{nowPosition}");
        Destroy(obj);
    }

    public void DestroyGoal(Vector2Int nowPosition)
    {
        GameObject obj = GetObjectByPosition(nowPosition);
        stageTable[nowPosition.y, nowPosition.x] = STAGE_TYPE.GROUND;
        Debug.Log($"GOAL{obj}");
        Destroy(obj);
    }
}
