using UnityEngine;
using UnityEngine.Video;

public class SafeVideoLoop : MonoBehaviour
{
    private VideoPlayer vp;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.prepareCompleted += OnVideoPrepared;
        vp.Prepare();
    }
    void OnVideoPrepared(VideoPlayer source)
    {
        source.Play();
    }
    void OnDestroy()
    {
        if (vp != null)
            vp.prepareCompleted -= OnVideoPrepared;
    }
}