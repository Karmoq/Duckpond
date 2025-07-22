using System.Net;
using TMPro;
using UnityEngine;

public class DuckLabel : MonoBehaviour
{
    public Duck Duck;

    public Transform LabelTransform;
    public TMP_Text LabelText;

    private bool _isInitialized = false;

    private bool TryInitialize()
    {
        if (_isInitialized)
            return true;
        
        if (!Duck || string.IsNullOrEmpty(Duck.TwitchName))
            return false;

        LabelText.text = Duck.TwitchName;
        _isInitialized = true;
        return true;
    }
    
    public void Update()
    {
        if (!TryInitialize())
            return;
        
        var camera = MainCamera.Instance;
        
        LabelTransform.LookAt(camera.transform);
    }
}
