
using UnityEngine;

public class Customer_02_Idle_State : State
{
    Customer_02 owner;

    public Customer_02_Idle_State(Customer_02 owner)
    {
        this.owner = owner;
    }

    public override void Enter()
    {
        Debug.Log("Entering Idle");
    }

    public override void Execute()
    {
        // Customer waits
    }

    public override void Exit()
    {
        Debug.Log("Exiting Idle");
    }
}
