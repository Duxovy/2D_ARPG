using UnityEngine;
using UnityEngine.SceneManagement;
public class Door : MonoBehaviour, IInteractable
{
    public string targetSpawnID;
    public enum SceneList
    {
        World1,
        World2,
        World3,
        World4,
        Base,
        SafeHouse1,
        SafeHouse2,
        SafeHouse3,
        SafeHouse4,
        SafeHouse5,
        SafeHouse6,
        FinalLevel,
        House1,
        House2
    }
    public SceneList targetScene;
    public void Interact(GameObject interactor)
    {
        if(interactor.CompareTag("Player"))
        {
            PlayerManager.TargetSpawnID = targetSpawnID;
            SceneManager.LoadScene(targetScene.ToString());
        }
    }
}