using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/EnemyDetected")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "EnemyDetected", message: "[agent] has spoted [enemy]", category: "Events", id: "5ef4b6fc9c102166fe22fcaa3428c532")]
public sealed partial class EnemyDetected : EventChannel<GameObject, GameObject> { }

