using UnityEngine;

public class Customer_02 : MonoBehaviour
{

    public float speed = 2f; // movement speed
    public float drinkTime = 5f; // time spent at the table
    
    
    int stage = 0; // tracks customer progress.
    public Mcbrista_AI barista;
    public GameObject tablePoint;
    public GameObject exitPoint;
    public GameObject mess03;
    public GameObject seek_me;

    State_Manager sm = new State_Manager();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sm.ChangeState(new Customer_02_Idle_State(this));
    }

    // Update is called once per frame
    void Update()
    {
        sm.Update();
        if (stage == 0 && barista != null && barista.coffeeDelivered)
        {
            seek_me = tablePoint;

            sm.ChangeState(new Customer_02_MovingState(this));

            stage = 1;
        }
    }
}
