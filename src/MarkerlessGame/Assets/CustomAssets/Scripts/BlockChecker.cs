using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public class BlockChecker : MonoBehaviour
{
    public string targetTag;
    public Hurtbox targetHurtbox;

    private List<Collider> _markersInRegion = new List<Collider>();
    public bool isBlocking = false;

    private void OnTriggerEnter(Collider other)
    {
        GameObject obj = other.gameObject;

        if (obj.CompareTag(targetTag) && obj.TryGetComponent<BlockMarker>(out BlockMarker blockMarker))
        {
            Debug.Log("Collider does have desired tag and block marker. Current list size: " + _markersInRegion.Count);

            if (_markersInRegion.Count < 2)
            {
                Debug.Log("adduing to list");

                _markersInRegion.Add(other);

                if (_markersInRegion.Count == 2)
                {
                    Debug.Log("Now blocking!");
                    isBlocking = true;
                    DoBlock(isBlocking);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_markersInRegion.Contains(other))
        {
            _markersInRegion.Remove(other);

            if (_markersInRegion.Count < 2)
            {
                Debug.Log("No longer blocking!");
                isBlocking = false;
                DoBlock(isBlocking);
            }
        }
    }

    private void DoBlock(bool doBlock)
    {
        targetHurtbox.isListening = !doBlock;
    }
}
