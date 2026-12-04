using UnityEngine;

public enum GameObjectEventType
{ 
 Death, SpawnParticles, None
}
[CreateAssetMenu(fileName = "GameObjectChannel", menuName = "Events/GameObjectChannel")]
public class GameObjectEventChannel : GenericEventChannel<GameObject>
{
  
}