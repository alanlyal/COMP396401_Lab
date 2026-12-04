using UnityEngine;

public class CanonBall : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEvent;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Enemy>() != null)
        {
            GameObject enemy = collision.gameObject;
            _goEvent?.RaiseEvent(enemy, GameObjectEventType.SpawnParticles);
            _goEvent?.RaiseEvent(enemy, GameObjectEventType.Death);
            Destroy(enemy);
        }
    }
}
