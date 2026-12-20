using TMPro;
using UnityEngine;

// Realtime FPS counter overlay - updates every 0.5 seconds and color-codes performance
// Green = 80+ FPS (smooth VR), Yellow = 50-80 FPS, Red = below 50 (reprojection kicking in)
public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private float updateInterval = 0.5f;

    private float _timer;
    private int _frameCount;

    private void Update()
    {
        _timer += Time.unscaledDeltaTime;
        _frameCount++;

        if (_timer >= updateInterval)
        {
            // Calculate average FPS over interval
            int fps = Mathf.RoundToInt(_frameCount / _timer);
            if (fpsText != null)
            {
                fpsText.text = $"FPS: {fps}";
                // Color code for quick performance assessment (critical in VR to watch for drops)
                fpsText.color = fps >= 80 ? Color.green : (fps >= 50 ? Color.yellow : Color.red);
            }
            _timer = 0f;
            _frameCount = 0;
        }
    }
}
