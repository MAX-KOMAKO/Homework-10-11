using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    private const KeyCode RESTART_KEY = KeyCode.R;

    [SerializeField] private Transform _npc;
    [SerializeField] private Transform _player;
    
    [SerializeField] private float _zoneRadius = 5f;
    [SerializeField] private float _maxOutOfZoneTime = 2f;
    [SerializeField] private float _victoryTime = 15f;
    
    [SerializeField] private TextMeshPro _timerText;
    [SerializeField] private ParticleSystem _deathParticles;

    private float _timeOutsideZone;
    private float _totalSurvivedTime;
    
    private bool _isGameOver;
    private bool _isVictory;
    
    private Vector3 _npcStartPosition;
    private Vector3 _playerStartPosition;
    
    private NPC _npcMovement;
    private Ghost _playerMovement;
    private CharacterController _playerController;
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
        
        _npcStartPosition = _npc.position;
        _playerStartPosition = _player.position;
        
        _npcMovement = _npc.GetComponent<NPC>();
        _playerMovement = _player.GetComponent<Ghost>();
        
        _playerController = _player.GetComponent<CharacterController>();
        ResetGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(RESTART_KEY))
        {
            RestartGame();
            return;
        }

        if (_isGameOver || _isVictory)
        {
            return;
        }

        float distance = Vector3.Distance(_npc.position, _player.position);

        if (distance > _zoneRadius)
        {
            _timeOutsideZone += Time.deltaTime;
            if (_timeOutsideZone >= _maxOutOfZoneTime)
            {
                LoseGame();
                return;
            }
        }
        else
        {
            _timeOutsideZone = 0f;
        }

        _totalSurvivedTime += Time.deltaTime;
        float remainingTime = _victoryTime - _totalSurvivedTime;

        if (_totalSurvivedTime >= _victoryTime)
        {
            WinGame();
            return;
        }

        UpdateTimerDisplay(remainingTime);
        SetTimerPositionOverTarget(_npc);
    }

    private void UpdateTimerDisplay(float remainingTime)
    {
        if (remainingTime < 0f)
        {
            remainingTime = 0f;
        }

        _timerText.text = $"Осталось: {remainingTime:F1} сек.";

        float threshold = _victoryTime / 3f;
        _timerText.color = remainingTime <= threshold ? Color.red : Color.white;
    }

    private void SetTimerPositionOverTarget(Transform target)
    {
        if (_camera == null) return;

        _timerText.transform.position = target.position + Vector3.up * 2f;

        _timerText.transform.LookAt(_camera.transform);
        Vector3 euler = _timerText.transform.eulerAngles;
        
        euler.x = 0f;
        euler.z = 0f;
        
        _timerText.transform.eulerAngles = euler;

        if (Vector3.Dot(_timerText.transform.forward, _camera.transform.forward) < 0f)
        {
            _timerText.transform.Rotate(0f, 180f, 0f);
        }
    }

    private void ShowGameOverMessage(bool won)
    {
        string title = won ? "ПОБЕДА!" : "ПОРАЖЕНИЕ!";
        string debugMsg = won ? "Вы победили! Вы продержались достаточно долго." : "Вы проиграли! Вы вышли из зоны слишком надолго.";
        
        _timerText.text = $"{title}\nНажмите R, чтобы повторить";
        _timerText.color = Color.white;
        
        SetTimerPositionOverTarget(_player);
        
        Debug.Log($"{debugMsg} Нажмите R, чтобы повторить.");
    }

    private void LoseGame()
    {
        _isGameOver = true;
        
        ShowGameOverMessage(false);
        DisablePlayer(true);
    }

    private void WinGame()
    {
        _isVictory = true;
        
        ShowGameOverMessage(true);
        FreezePlayer();
    }

    private void FreezePlayer()
    {
        _playerMovement.enabled = false;
        _playerController.enabled = false;
    }

    private void DisablePlayer(bool playParticles)
    {
        _playerMovement.enabled = false;
        _playerController.enabled = false;
        
        if (playParticles && _deathParticles != null)
        {
            _deathParticles.gameObject.SetActive(true);
            _deathParticles.transform.position = _player.position + Vector3.up * 1f;
            _deathParticles.Play();
        }
        _player.gameObject.SetActive(false);
    }

    private void RestartGame()
    {
        _player.gameObject.SetActive(true);
        _player.position = _playerStartPosition;
        
        _npc.position = _npcStartPosition;
        
        _playerMovement.enabled = true;
        _playerController.enabled = true;
        
        if (_deathParticles != null)
        {
            _deathParticles.gameObject.SetActive(true);
            _deathParticles.Stop();
        }
        ResetGame();
    }

    private void ResetGame()
    {
        _timeOutsideZone = 0f;
        _totalSurvivedTime = 0f;
        
        _isGameOver = false;
        _isVictory = false;
        
        _timerText.color = Color.white;
        _timerText.text = "Осталось: 15.0 сек.";
        
        SetTimerPositionOverTarget(_npc);
        
        _npcMovement.enabled = true;
        _playerMovement.enabled = true;
        _playerController.enabled = true;
        
        if (_deathParticles != null)
        {
            _deathParticles.Stop();
        }
    }
}
