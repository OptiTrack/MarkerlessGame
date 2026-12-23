using UnityEngine;

public class ZTargetingFlat : MonoBehaviour
{
    public GameObject _targetObject;

    // LateUpdate is called once per frame after every Update call
    void LateUpdate()
    {
        Vector3 _targetPosition = new Vector3(_targetObject.transform.position.x, transform.position.y, _targetObject.transform.position.z);
        transform.LookAt(_targetPosition);
    }
}
