using UnityEngine;

public class MyScript : MonoBehaviour
{

    public string myMessage = "New message!!";
    public int myInt = 1; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("This is a message");
    }

    // Update is called once per frame
    void Update()
    {
        if(myInt + 2 == 6){

        Debug.Log(myMessage);
        }else{
            Debug.Log("NOt True");
        }
        
    }
}
