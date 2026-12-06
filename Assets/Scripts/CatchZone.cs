using UnityEngine;

public sealed class CatchZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var item = other.GetComponentInParent<CatchItem>();
        if (item == null) return;

        var director = FindAnyObjectByType<CatchGameDirector>();
        if (director != null) director.RegisterCatch(item.gameObject.tag);
        Destroy(item.gameObject);
    }
}
