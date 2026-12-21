using System;
using UnityEngine;

public class CustomerObject : MonoBehaviour
{
    public event EventHandler OnCustomerArrive;
    public event EventHandler OnCustomerLeave;
    public Sprite[] customerSprites;
    public Transform startPos, middlePos, endPos;

    public Vector2 curPos, targetPos;
    public float moveSpeed, dist = 1;
    SpriteRenderer sR;

    private void Start()
    {
        sR = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (dist < 1) 
        {
            dist += Time.deltaTime * moveSpeed;

            if (dist >= 1) 
            {
                dist = 1;

                if (targetPos == (Vector2)middlePos.position)
                {
                    CustomerArrive();
                }
                else if (targetPos == (Vector2)endPos.position) 
                {
                    CustomerLeave();
                }
            }
            transform.position = Vector2.Lerp(curPos, targetPos, dist);
        }
    }

    public void EndCustomer() 
    {
        targetPos = endPos.position;
        curPos = middlePos.position;
        dist = 0;
    }

    public void ResetCustomer(int index)
    {
        sR.sprite = customerSprites[index];
        transform.position = startPos.position;
        targetPos = middlePos.position;
        curPos = startPos.position;
        dist = 0;
    }

    private void CustomerArrive() 
    {
        OnCustomerArrive?.Invoke(this, EventArgs.Empty);
    }

    private void CustomerLeave() 
    {
        OnCustomerLeave?.Invoke(this, EventArgs.Empty);
    }
}
