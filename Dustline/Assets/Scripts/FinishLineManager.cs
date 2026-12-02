using UnityEngine;

public class FinishLineManager : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            Debug.Log("Player has crossed the finish line!");
            // You can add additional logic here, such as stopping the timer or triggering a win condition.
            
        }
    }
}
