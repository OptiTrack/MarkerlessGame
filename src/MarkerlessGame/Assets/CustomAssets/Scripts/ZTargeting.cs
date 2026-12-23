using UnityEngine;

public class ZTargeting : MonoBehaviour
{
    public GameObject _targetObject;

    // LateUpdate is called once per frame after every Update call
    void LateUpdate()
    {
        transform.LookAt(_targetObject.transform);
    }
}
