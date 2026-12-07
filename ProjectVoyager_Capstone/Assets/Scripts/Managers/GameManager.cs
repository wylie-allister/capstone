using System.Collections;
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

    private bool _hasPlayedIntroDirector = false;

    private void Awake()
    {
        if (instance != null && instance != this)
            Destroy(this.gameObject);
        else
            instance = this;
    }

    private void Start()
    {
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
            playerReference.TogglePlayerMeshVisibility();
        }
            
    }

}
