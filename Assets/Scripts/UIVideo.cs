using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Plays a (transparent) video inside a UI RawImage so it can be layered between other UI elements.
// Put this on a RawImage, assign the clip, done — no Render Texture asset needed.
[RequireComponent(typeof(RawImage))]
[RequireComponent(typeof(VideoPlayer))]
public class UIVideo : MonoBehaviour
{
    [SerializeField] private VideoClip clip;

    private RawImage rawImage;
    private VideoPlayer player;
    private RenderTexture renderTexture;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        player = GetComponent<VideoPlayer>();

        if (clip != null) player.clip = clip;

        int width = player.clip != null ? (int)player.clip.width : 1920;
        int height = player.clip != null ? (int)player.clip.height : 1080;

        renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        renderTexture.Create();

        player.playOnAwake = false;
        player.isLooping = true;
        player.renderMode = VideoRenderMode.RenderTexture;
        player.targetTexture = renderTexture;
        player.audioOutputMode = VideoAudioOutputMode.None;

        rawImage.texture = renderTexture;
        rawImage.raycastTarget = false;
    }

    private void OnEnable()
    {
        // Hide until the first frame is ready so there's no black/white flash.
        rawImage.enabled = false;
        ClearTexture();
        player.prepareCompleted += OnPrepared;
        player.Prepare();
    }

    private void OnDisable()
    {
        player.prepareCompleted -= OnPrepared;
        player.Stop();
    }

    private void OnPrepared(VideoPlayer source)
    {
        source.frame = 0;
        source.Play();
        rawImage.enabled = true;
    }

    private void ClearTexture()
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.clear);
        RenderTexture.active = previous;
    }

    private void OnDestroy()
    {
        if (renderTexture != null) renderTexture.Release();
    }
}
