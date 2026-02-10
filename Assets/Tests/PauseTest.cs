using UnityEngine;

public class PausePanelDebug : MonoBehaviour
{
    private void OnEnable() => Debug.Log("[PausePanelDebug] PausePanel ENABLED");
    private void OnDisable() => Debug.Log("[PausePanelDebug] PausePanel DISABLED");
}
