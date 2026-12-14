using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameSession : MonoBehaviour
{
    public float moveSpeed = 1f;
    public List<GameObject> playerObjs;
    GameObject playerObj;
    public Player currentPlayer { get; set; }
    public Location currentLocation { get; set; }
    private void Start()
    {
        currentPlayer = new Player(10);
        ChangeLocation(Vector2Int.zero);
    }

    private void Update()
    {
        MovePlayer();
    }

    private void MovePlayer() 
    {
        Vector2 nextMove = InputHandler.moveDir;
        nextMove.y = 0;
        playerObj.transform.position = (Vector2)playerObj.transform.position + nextMove.normalized * moveSpeed * Time.deltaTime;
    }

    public void ChangeLocation(Vector2Int newPos) 
    {
        currentLocation = LocationFactory.GetLocation(newPos);
        playerObj = playerObjs[currentLocation.id];
    }
}
