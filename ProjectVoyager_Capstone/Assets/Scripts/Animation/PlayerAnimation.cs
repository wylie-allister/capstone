using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] 
    private Animator _armAnimator;
    
    [SerializeField] 
    private Animator _legAnimator;

    public bool hasBat = false;

    public GameObject handBat;
    
    void Start()
    {
        handBat.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {


    }

    public void TriggerSlide()
    {
        _armAnimator.SetTrigger("Sliding");
        _legAnimator.SetTrigger("Sliding");
    }

    public void ToggleBat()
    {
        hasBat = !hasBat;
        _armAnimator.SetBool("hasBat", hasBat);
        handBat.SetActive(hasBat);
    }

}
