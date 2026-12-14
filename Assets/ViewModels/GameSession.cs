using UnityEngine;

public class GameSession : MonoBehaviour
{
    public float moveSpeed = 1f;
    public GameObject playerObj;
    public Player currentPlayer { get; set; }
    private void Start()
    {
        currentPlayer = new Player(10);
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
}
