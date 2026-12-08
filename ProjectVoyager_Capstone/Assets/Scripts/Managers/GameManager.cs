using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Player playerReference;

    [SerializeField] private PlayableDirector introDirector;
    [SerializeField] private SceneIntroOverlay sceneIntroOverlay;

    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private TextMeshProUGUI collectablesText;

    [SerializeField] private GameObject[] shippartIndicators;

    private PlayerCharacter _playerCharacter;

    private bool _hasPlayedIntroDirector = false;
    private bool _displayCollectableText = false;
    private int _indicatorsDisplayed = 0;

    [SerializeField] private Canvas endCanvas;

    private void Awake()
    {
        if (instance != null && instance != this)
            Destroy(this.gameObject);
        else
            instance = this;
    }

    private void Start()
    {
        endCanvas.enabled = false;
        _playerCharacter = playerReference.GetComponentInChildren<PlayerCharacter>();
        _displayCollectableText = false;
        
        foreach (GameObject indicator in shippartIndicators)
            indicator.SetActive(false);
        
        if (cinemachineBrain == null || cinemachineCamera == null || introDirector == null || sceneIntroOverlay == null)
            return;
        
        cinemachineCamera.Priority = 10;
        playerReference = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        playerReference.disableMovement = true;
        playerReference.TogglePlayerMeshVisibility();
        introDirector.stopped += SwapBackToMainCam;
    }

    private void OnDestroy()
    {
        if (cinemachineBrain == null || cinemachineCamera == null || introDirector == null || sceneIntroOverlay == null)
            return;
        
        introDirector.stopped -= SwapBackToMainCam;
    }

    private void Update()
    {
        HandleIntroDirector();
        collectablesText.text = _displayCollectableText ? $"Spaceship Parts Collected: {_playerCharacter.collectablesCount} / 4" : "";

        HandlePartIndicators();
    }

    private void HandleIntroDirector()
    {
        if (cinemachineBrain == null || cinemachineCamera == null || introDirector == null || sceneIntroOverlay == null)
            return;

        if (sceneIntroOverlay.hasFinished && !_hasPlayedIntroDirector)
        {
            introDirector.Play();
            _hasPlayedIntroDirector = true;
            cinemachineCamera.Priority = 10;
        }
    }

    private void SwapBackToMainCam(PlayableDirector director)
    {
        if (_hasPlayedIntroDirector && director == introDirector)
        {
            cinemachineCamera.Priority = 0;
            playerReference.disableMovement = false;
            _displayCollectableText = true;
            playerReference.TogglePlayerMeshVisibility();
        }
            
    }

    private void HandlePartIndicators()
    {
        for (int i = 0; i < shippartIndicators.Length; i++)
        {
            if (i <= _playerCharacter.collectablesCount - 1)
            {
                shippartIndicators[i].SetActive(true);
            }
        }
    }

    public void TriggerEnd()
    {
        playerReference.TogglePlayerMeshVisibility();
        playerReference.disableMovement = true;
        endCanvas.enabled = true;
    }

}
