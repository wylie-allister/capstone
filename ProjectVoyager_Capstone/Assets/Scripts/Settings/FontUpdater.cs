using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FontUpdater : MonoBehaviour
{

    public TMP_Text[] regularText;

    public TMP_FontAsset space;
    public TMP_FontAsset atkinHyp;

    public TMP_Dropdown fontSelect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void FontChanger()
    {
        if (fontSelect.value == 0)
        {
            for (int i = 0; i < regularText.Length; i++)
            {
                regularText[i].font = space;
            }
        }
        else if (fontSelect.value == 1)
        {
            for (int i = 0; i < regularText.Length; i++)
            {
                regularText[i].font = atkinHyp;
            }
        }
    }
}
