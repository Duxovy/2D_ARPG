using UnityEngine;
public class AdvancedEnvironmentController : MonoBehaviour
{
    public DayNightManager timeManager;
    [Header("Current Simple System")]
    public Camera mainCamera;
    public Gradient cameraBackgroundColor;
    [Header("Future Upgrades")]
    public SpriteRenderer daySkyBackground;
    public SpriteRenderer nightSkyBackground;
    void Update()
    {
        float timePercent = timeManager.currentTime / 24f;
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = cameraBackgroundColor.Evaluate(timePercent);
        } 
        if (daySkyBackground != null && nightSkyBackground != null)
        {
            float nightAlpha = CalculateNightAlpha(timeManager.currentTime);
            SetAlpha(nightSkyBackground, nightAlpha);
            SetAlpha(daySkyBackground, 1f - nightAlpha);
        }
    }
    private void SetAlpha(SpriteRenderer sr, float alpha)
    {
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }
    private float CalculateNightAlpha(float time)
    {
        return 0f;
    }
}