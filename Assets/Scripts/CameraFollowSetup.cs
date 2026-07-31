using UnityEngine;
using Unity.Cinemachine;
public class CameraFollowSetup : MonoBehaviour
{
    CinemachineCamera vcam;
    void Awake()
    {
        vcam = GetComponent<CinemachineCamera>();
    }
    void AssignPlayer()
    {
        if (PlayerManager.Instance != null)
        {
            vcam.Follow = PlayerManager.Instance.transform;
        }
    }
    void OnEnable()
    {
        Invoke(nameof(AssignPlayer), 0.1f);
    }
}