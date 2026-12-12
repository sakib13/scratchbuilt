using UnityEngine;

public class Variables : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
       int item =4;
       int price =25;
       int totalPrice = (item*price);
       Debug.Log(item + " items at " + price + " each costs " + totalPrice);
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
