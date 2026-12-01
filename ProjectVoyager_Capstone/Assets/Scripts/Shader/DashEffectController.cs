using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DashEffectController : MonoBehaviour
{
    [SerializeField] private float startContrast = 0.7f;
    [SerializeField] private float defaultContrast = 50.0f;
    [SerializeField] private float duration = 0.4f;
    
    public Material dashMat;
    private int _contrastID;

    private Coroutine _routine;
    
    void Start()
    {
        _contrastID = Shader.PropertyToID("_Contrast");
        dashMat.SetFloat(_contrastID, defaultContrast);
    }
    
    
    public void TriggerContrast()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
        }
        
        _routine = StartCoroutine(DashToggle(duration));
    }

    private IEnumerator DashToggle(float dur)
    {
        dashMat.SetFloat(_contrastID, startContrast);
        yield return new WaitForSeconds(dur);
        dashMat.SetFloat(_contrastID, defaultContrast);
        _routine = null;
    }
}
