using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChannelSettingsUI : MonoBehaviour
{
    public TMP_Text StatusMessage;
    
    public TMP_InputField ChannelNameInput;
    public Button JoinChannelButton;

    public TwitchManager TwitchManager;

    private void Awake()
    {
        ChannelNameInput.text = TwitchConfig.Instance.ChannelName;
    }
    
    private void OnEnable()
    {
        TwitchManager.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(TwitchManager.Instance.StatusMessage))
                StatusMessage.text = TwitchManager.Instance.StatusMessage;
        };
        
        JoinChannelButton.onClick.AddListener(OnJoinChannelClick);
    }
    
    private void OnDisable()
    {
        JoinChannelButton.onClick.RemoveListener(OnJoinChannelClick);
    }

    private void Update()
    {
        JoinChannelButton.gameObject.SetActive(TwitchManager.Instance.ConnectedChannelName != ChannelNameInput.text);
    }

    private void OnJoinChannelClick()
    {
        var newChannelName = ChannelNameInput.text;
        if (string.IsNullOrEmpty(newChannelName))
            return;
        
        TwitchManager.Instance.JoinChannel(newChannelName);
    }
}
