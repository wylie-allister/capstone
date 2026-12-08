using Unity.Cinemachine;
//using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public struct CameraInput
{
    public Vector2 Look;
}

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] CurrentSettings settings; 
    [SerializeField] private float sensitivity;
    [SerializeField] private float maxY = 90.0f;
    [SerializeField] private float minY = -90.0f;
    [SerializeField] private float controllerSensitivityScalar = 10.0f;
    [SerializeField] private float wallrideAngle = 30.0f;

    private Vector3 _eulerAngles;
    private float _currentSensitivity;
    public bool isGamepadActive = false;
    public float fov;
    private CinemachineCamera _camera;

    float curInputX;
    float curInputY;
    public void Initialize(Transform target)
    {
        _camera = GetComponentInChildren<CinemachineCamera>();
        fov = _camera.Lens.FieldOfView;
        
        settings = GameObject.Find("SettingsHandler").GetComponent<CurrentSettings>();
        // Set camera position and rotation to given camera target
        transform.position = target.position;
        transform.rotation = target.rotation;

        // Set transform + _eulerAngles var to given camera target euler angles
        transform.eulerAngles = _eulerAngles = target.eulerAngles;

        sensitivity = settings.sett.cameraSensitivity;
        // Set the current sensitivity to 
        _currentSensitivity = sensitivity;
        

        RenderSettings.skybox.SetFloat("_Rotation", 180 );
        
    }

    public void WallRideLean(bool leftWall, bool rightWall, Stance stance)
    {
        float targetAngle = 0f;
        
        if (leftWall && stance == Stance.Wallride)
            targetAngle = -wallrideAngle;
        else if (rightWall && stance == Stance.Wallride)
            targetAngle = wallrideAngle;
        
        _eulerAngles.z = Mathf.LerpAngle(_eulerAngles.z, targetAngle, Time.deltaTime * 5.0f);

        transform.eulerAngles = _eulerAngles;
    }

    public void UpdateRotation(CameraInput input)
    {

        _camera.Lens.FieldOfView = fov;
        
        //added these here as well to update sensitivity if changed in settings :)
        sensitivity = settings.sett.cameraSensitivity;
        _currentSensitivity = sensitivity;

        // If gamepad is being used, scale the sensitivity accordingly
        // This should probably be changed as I dont believe a direct increase in sensitivity is how this should
        // be handled but it works for right now :D -Brandon
        _currentSensitivity = isGamepadActive ? sensitivity * controllerSensitivityScalar : sensitivity;

        if (settings.xYes)
        {
            curInputX = -input.Look.x;
        }
        else
        {
            curInputX = input.Look.x;
        }

        if (settings.yYes)
        {
            curInputY = input.Look.y;
        }
        else
        {
            curInputY = -input.Look.y;
        }

            // Update euler angles with input
            //modify this for camera inversion - allister to allister
            _eulerAngles += new Vector3(curInputY, curInputX) * _currentSensitivity;

        // I think this is an alright way of doing this lmao
        // "The inner-machinations of eulerangles is an enigma" - Brandon
        // this allows us to keep track of -180 to 180 degree motion
        // as euler angles only returns 0 to 360 (which is useless for clamping)
        float currentRotationX = _eulerAngles.x;
        if (currentRotationX > 180.0f)
        {
            currentRotationX -= 360.0f;
        }

        // Update new clamped x val for eulerangles
        _eulerAngles.x = Mathf.Clamp(currentRotationX, minY, maxY);
        
        // Apply new eulerangles to transform
        transform.eulerAngles = _eulerAngles;
    }

    // Updates the transform position from the given target position
    public void UpdatePosition(Transform target)
    {
        transform.position = target.position;
    }
}
