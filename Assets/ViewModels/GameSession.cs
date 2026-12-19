using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem.DualShock.LowLevel;
using System;
using Unity.VisualScripting;

public class GameSession : MonoBehaviour
{
    private GameObject _playerObj;
    public GameObject cam;
    public float moveSpeed = 1f;
    public List<GameObject> playerObjs;
    public List<TeleportLocation> camLocations;
    public Player currentPlayer { get; set; }
    public Location currentLocation { get; set; }
    public IInteractable currentInteract { get; set; }
    public IEncounter currentEncounter 
    { 
        get { return currentEncounter; }
        set 
        {
            if (currentEncounter != null) 
            {
                currentEncounter.onEncounterEnd -= EndEncounter;
            }
            
            currentEncounter = value;

            if (currentEncounter != null) 
            {
                currentEncounter.onEncounterEnd += EndEncounter;
            }
        }
    }
    private void Start()
    {
        currentPlayer = new Player(10);
        ChangeLocation(Vector2Int.zero);
        InputHandler.OnInteract += DoInteraction;
    }

    private void Update()
    {
        MovePlayer();
        CheckInteractables();
        MoveCamera();
    }

    private void MovePlayer() 
    {
        Vector2 nextMove = InputHandler.moveDir;
        nextMove.y = 0;
        _playerObj.transform.position = (Vector2)_playerObj.transform.position + nextMove.normalized * moveSpeed * Time.deltaTime;
    }

    private void MoveCamera() 
    {
        if (currentLocation.moveableCam)
        {
            cam.transform.position = new Vector3(_playerObj.transform.position.x, currentLocation.yPos, cam.transform.position.z);
        }
    }

    private void CheckInteractables() 
    {
        RaycastHit2D lHit = Physics2D.Raycast(_playerObj.transform.position, Vector2.left, 1);
        RaycastHit2D rHit = Physics2D.Raycast(_playerObj.transform.position, Vector2.right, 1);

        if (lHit && rHit)
        {
            if (lHit.distance < rHit.distance)
            {
                currentInteract = lHit.collider.gameObject.GetComponent<MonoBehaviour>() as IInteractable;
            }
            else
            {
                currentInteract = rHit.collider.gameObject.GetComponent<MonoBehaviour>() as IInteractable;
            }
        }
        else if (lHit)
        {
            currentInteract = lHit.collider.gameObject.GetComponent<MonoBehaviour>() as IInteractable;
        }
        else if (rHit)
        {
            currentInteract = rHit.collider.gameObject.GetComponent<MonoBehaviour>() as IInteractable;
        }
        else 
        {
            currentInteract = null;
        }
    }

    private void DoInteraction(object sender, EventArgs eventArgs) 
    {
        currentInteract?.Interact();
    }
    private void EndEncounter(object sender, EventArgs eventArgs) { }

    public void ChangeLocation(Vector2Int newPos) 
    {
        currentLocation = LocationFactory.GetLocation(newPos);
        _playerObj = playerObjs[currentLocation.id];

        if (!currentLocation.moveableCam)
        {
            cam.transform.position = new Vector3(camLocations.FirstOrDefault(l => l.id == currentLocation.id).transform.position.x, currentLocation.yPos, cam.transform.position.z);
        }
    }
}
