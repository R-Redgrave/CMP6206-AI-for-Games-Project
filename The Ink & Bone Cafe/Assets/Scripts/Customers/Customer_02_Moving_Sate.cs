
using UnityEngine;

public class Customer_02_Moving_State : State
{
    Customer_02 owner;

    public Customer_02_Moving_State(Customer_02 owner)
    {
        this.owner = owner;
    }

    public override void Enter()
    {
        Debug.Log("Entering Moving");
    }

    public override void Execute()
    {
        if (owner.seek_me == null)
            return;

        //if (owner.sensor != null && owner.sensor.detected && owner.seek_me !=owner.queueBack)
        //    return;

        Vector3 direction = owner.seek_me.transform.position
                            - owner.transform.position;

        direction.y = 0f;

        if (direction.magnitude > 0.5f)
        {
            owner.transform.Translate(
                direction.normalized * owner.speed * Time.deltaTime,
                Space.World
            );
        }
    }

    public override void Exit()
    {
        Debug.Log("Exiting Moving");
    }
}
