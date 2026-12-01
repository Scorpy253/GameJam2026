using UnityEngine;
using UnityEngine.SceneManagement;
using DiscordRPC;

public class DiscordPresenceManager : MonoBehaviour
{
    public static DiscordPresenceManager Instance { get; private set; }
    [SerializeField] private string applicationId = "1577343542932668526";
    private DiscordRpcClient client;
    private Timestamps activeTimestamp;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        client = new DiscordRpcClient(applicationId);
        client.Initialize();
        SetMenuPresence();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            DisposeClient();
        }
    }

    private void OnApplicationQuit()
    {
        DisposeClient();
    }

    private void DisposeClient()
    {
        if (client != null)
        {
            client.Dispose();
            client = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
            SetMenuPresence();
    }

    public void SetMenuPresence()
    {
        activeTimestamp = Timestamps.Now;
        UpdatePresence("In Main Menu", "Preparing spells");
    }

    public void SetArenaPresence(SpellsList.Element element)
    {
        activeTimestamp = Timestamps.Now;
        UpdatePresence("In Combat", $"{element} Arena");
    }

    public void UpdatePresence(string details, string state, string largeImageKey = "game_logo")
    {
        if (client == null || !client.IsInitialized) return;

        client.SetPresence(new RichPresence()
        {
            Details = details,
            State = state,
            Timestamps = activeTimestamp ?? Timestamps.Now,
            Assets = new Assets()
            {
                LargeImageKey = largeImageKey,
                LargeImageText = Application.productName
            }
        });
    }
}