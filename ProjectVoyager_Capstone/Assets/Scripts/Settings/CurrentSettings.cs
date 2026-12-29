using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class CurrentSettings : MonoBehaviour
{
    InputAction save;
    InputAction toggleMenu;
    InputAction esc;

    public Slider camSens;
    public Slider mVol;
    public string json; 
    public GameObject obMenu;

    public GameObject genMenu;
    public GameObject auMenu;
    public GameObject viMenu;
    public GameObject HUDMenu;
    public GameObject rbMenu;

    public FMODUnity.EventReference escape;

    public bool isOpen = false;
    public GameObject saveButton;

    private bool _toggle = false;

    public Toggle xTog;
    public Toggle yTog;
    public bool xYes = false;
    public bool yYes = false;

    public StartMenuControllerTwo smct;
    public SettingsState sett = new SettingsState();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        save = InputSystem.actions.FindAction("Save JSON");
        toggleMenu = InputSystem.actions.FindAction("Toggle Menu");
        esc = InputSystem.actions.FindAction("Escape");
        sett.cameraSensitivity = 0.2f;
        
        obMenu.SetActive(false);

        sett.masterVolume = 1.0f;
        mVol.value = 1.0f;
        camSens.value = 0.2f;

    }

    // Update is called once per frame
    void Update()
    {
        //sett.cameraSensitivity = 0.2f;

       
        if (save.IsPressed())
        {
            SaveJSON(sett);
        }
        LoadJSON(sett);
        Menu();
        EscapeMenu();
        InvertToggle();
    }

    public void InvertToggle()
    {
        //there's 100% a better way to do this however my meds haven't kicked in
        //xYes = xTog.isOn;
        //yYes = yTog.isOn; - I dont wanna mess with it cause that comments hilarious -bc
        
        if (xTog.isOn)
        {
            xYes = true;
        }
        else if (!xTog.isOn)
        {
            xYes = false;
        }

        if (yTog.isOn)
        {
            yYes = true;
        }
        else if (!yTog.isOn)
        {
            yYes = false;
        }
    }

    public void ToggleIsOpen()
    {
        isOpen = false;
    }
    public void EscapeMenu()
    {

        if (esc.WasPressedThisFrame() && !rbMenu.activeSelf && isOpen)
        {
            FMODUnity.RuntimeManager.PlayOneShot(escape);
            genMenu.SetActive(false);
            auMenu.SetActive(false); 
            viMenu.SetActive(false);
            HUDMenu.SetActive(false);
            obMenu.SetActive(true);
        }



        if (esc.WasPressedThisFrame() && rbMenu.activeSelf)
        {
            FMODUnity.RuntimeManager.PlayOneShot(escape);
            genMenu.SetActive(true);
            rbMenu.SetActive(false);
        }
    }

    public void SaveButton()
    {
        SaveJSON(sett);
        isOpen = false;
        
        obMenu.SetActive(isOpen);
        smct.ReenableCanvas();

    }

    public void SaveJSON(SettingsState setti)
    {
        //move this to its own section later
        sett.cameraSensitivity = camSens.value;
        sett.masterVolume = mVol.value;
        json = JsonUtility.ToJson(setti); 
    }

    public void LoadJSON(SettingsState setti)
    {
        setti = JsonUtility.FromJson<SettingsState>(json);
        
    }

    // Shitty form of manual toggle -bc used for start menu settings
    public void ManualToggle()
    {
        _toggle = true;
        if (!_toggle) return;
        
        isOpen = !isOpen;
        obMenu.SetActive(isOpen);
        
        
        _toggle = false;
    }

    public void Menu()
    {
        if (toggleMenu.WasPerformedThisFrame())
        {
            isOpen = !isOpen;
            obMenu.SetActive(isOpen);
            
        }
    }

    public void MenuForStarters()
    {
        isOpen = !isOpen;
        obMenu.SetActive(isOpen);
    }
}
