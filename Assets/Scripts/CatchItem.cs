using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class CatchItem : MonoBehaviour
{
    [SerializeField] private float destroyBelowY = -0.3f;
    private bool missReported;

    private void Update()
    {
        if (!missReported && transform.position.y < destroyBelowY)
        {
            missReported = true;
            var director = FindAnyObjectByType<CatchGameDirector>();
            if (director != null) director.RegisterMiss(gameObject.tag);
            Destroy(gameObject);
        }
    }
}
