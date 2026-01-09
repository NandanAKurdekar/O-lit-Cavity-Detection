using UnityEngine;

public class SpinnerRotate : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0f, 0f, -200f * Time.deltaTime);
    }
}
