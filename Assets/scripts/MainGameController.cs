using UnityEngine;
using TMPro;
using Unity.Cinemachine;

public class MainGameController : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEvent;
    [SerializeField] private BoolEventChannel _boolEvent;
    [SerializeField] private PlayerDataSO _playerData;
    [SerializeField] private TMP_Text _uiText;
    [SerializeField] private AudioClip _dyingAudioClip;
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _playerFollowCam;
    [SerializeField] private GameObject _mainCam;

    private float timer = 0f;
    private bool _chasePlayer = false;

    private void OnEnable()
    {
        _goEvent.OnEventTypeRaised += AudioEvent;
        GameObject playerBody = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        GameObject playerFollowCam = Instantiate(_playerFollowCam, Vector3.zero, Quaternion.identity);
        playerFollowCam.GetComponent<CinemachineCamera>().Target = new CameraTarget
        {
            TrackingTarget = playerBody.transform.GetChild(0).transform
        };
        Instantiate(_mainCam, Vector3.zero, Quaternion.identity);
        _goEvent?.RaiseEvent(playerBody);

    }
    private void OnDisable()
    {
        _goEvent.OnEventTypeRaised -= AudioEvent;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 15f)
        {
            _chasePlayer = !_chasePlayer;
            _boolEvent.RaiseEvent(_chasePlayer);
            UpdateUiText(_chasePlayer);
            timer = 0f;
        }
    }
 
    private void UpdateUiText(bool status)
    {
        _uiText.text = _playerData.Status.ToString();
    }
    private void AudioEvent(GameObject target, GameObjectEventType eventType)
    {
        if (eventType == GameObjectEventType.Death)
        {
            AudioSource.PlayClipAtPoint(_dyingAudioClip, target.transform.position);
        }
        else if (eventType == GameObjectEventType.SpawnParticle)
        {
            Debug.Log("spawn particles");
        }
    }
}