using System.Data;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] StageManager stageManager;
    PlayerManager playerManager;
    public int Score;

    public enum DIRECTION
    {
        UP,
        DOWN,
        RIGHT,
        LEFT,
    }

    void MoveToNextPosition(DIRECTION direction)
    {
        Vector2Int currentPlayerPosition = stageManager.GetObjPosition(playerManager.gameObject);
        Vector2Int nextPlayerPosition = GetNextPosition(currentPlayerPosition, direction);
        if (stageManager.IsWall(nextPlayerPosition))
        {
           return;
        }
        else if(stageManager.IsBlock(nextPlayerPosition))
        {
            if (stageManager.IsGOAL(GetNextPosition(nextPlayerPosition, direction)))
            {
                Debug.Log($"GAOL{stageManager.GetObjectByPosition(new Vector2Int(1,1))}");
                stageManager.DestroyGoaledBlock(nextPlayerPosition);
                stageManager.DestroyGoal(GetNextPosition(nextPlayerPosition, direction));
                Score += 1;
                if(Score == stageManager.Blocks)
                {
                    Debug.Log("クリア");
                    StartCoroutine(nextStageCroutine());
                }
            }
            else if (stageManager.IsWall(GetNextPosition(nextPlayerPosition, direction))||stageManager.IsBlock(GetNextPosition(nextPlayerPosition, direction)))
            {
                return;
            }
            else
            {
                stageManager.UpdateObjectPosition(nextPlayerPosition, GetNextPosition(nextPlayerPosition, direction), StageManager.STAGE_TYPE.BLOCK);
            }
        }
        playerManager.Move(stageManager.GetScreenPositionFromTileTable(nextPlayerPosition), direction);
        stageManager.SetObjPositionOnStage(playerManager.gameObject, nextPlayerPosition);
        stageManager.UpdateStageTableForPlayer(currentPlayerPosition, nextPlayerPosition);
    }
    void Start()
    {
        stageManager.LoadStageData();
        stageManager.CreateStage();
        playerManager = stageManager.GetPlayerManager();
        Score = 0;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            MoveToNextPosition(DIRECTION.UP);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            MoveToNextPosition(DIRECTION.DOWN);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveToNextPosition(DIRECTION.LEFT);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveToNextPosition(DIRECTION.RIGHT);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(ResetCroutine());
            Debug.Log("リセット");
        }
    }

    Vector2Int GetNextPosition(Vector2Int currentPosition, DIRECTION direction)
    {
        return direction switch
        {
            DIRECTION.UP => currentPosition + Vector2Int.up,
            DIRECTION.DOWN => currentPosition + Vector2Int.down,
            DIRECTION.LEFT => currentPosition + Vector2Int.left,
            DIRECTION.RIGHT => currentPosition + Vector2Int.right,
            _ => currentPosition,
        };
    }
    IEnumerator ResetCroutine()
    {
        stageManager.Reset();
        yield return null;
        playerManager = stageManager.GetPlayerManager();
        Score = 0;
    }
    IEnumerator nextStageCroutine()
    {
        stageManager.nextStage();
        yield return null;
        playerManager = stageManager.GetPlayerManager();
        Score = 0;
    }

}
