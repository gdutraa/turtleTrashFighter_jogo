using UnityEngine;

public class RemoteAuthSession : MonoBehaviour
{
    private const string PrefsUsernameKey = "RemoteAuthSession.Username";
    private const string PrefsTokenKey = "RemoteAuthSession.AccessToken";

    public static RemoteAuthSession instance { get; private set; }

    public string Username { get; private set; } = string.Empty;
    public string AccessToken { get; private set; } = string.Empty;

    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        RestoreFromPrefs();
    }

    public void SetSession(string username, string accessToken)
    {
        Username = username ?? string.Empty;
        AccessToken = accessToken ?? string.Empty;
        SaveToPrefs();

        bool tokenSaved = !string.IsNullOrWhiteSpace(AccessToken);
        Debug.Log($"[Auth] Sessão atualizada. Username='{Username}' | Token salvo: {tokenSaved} | Tamanho: {AccessToken.Length} chars");
    }

    public void Logout()
    {
        Username = string.Empty;
        AccessToken = string.Empty;
        ClearPrefs();
        Debug.Log("[Auth] Sessão encerrada e token removido.");
    }

    public bool HasStoredSession()
    {
        return !string.IsNullOrWhiteSpace(Username) || !string.IsNullOrWhiteSpace(AccessToken);
    }

    private void SaveToPrefs()
    {
        PlayerPrefs.SetString(PrefsUsernameKey, Username);
        PlayerPrefs.SetString(PrefsTokenKey, AccessToken);
        PlayerPrefs.Save();
    }

    private void RestoreFromPrefs()
    {
        Username = PlayerPrefs.GetString(PrefsUsernameKey, string.Empty);
        AccessToken = PlayerPrefs.GetString(PrefsTokenKey, string.Empty);

        if (!string.IsNullOrWhiteSpace(AccessToken))
        {
            Debug.Log($"[Auth] ✓ Sessão restaurada do PlayerPrefs");
            Debug.Log($"[Auth]   Username: '{Username}'");
            Debug.Log($"[Auth]   Token tamanho: {AccessToken.Length} chars (conteúdo não exibido por segurança)");
        }
        else
        {
            Debug.Log("[Auth] ✗ Nenhum token encontrado no PlayerPrefs (PlayerPrefs vazio ou primeira execução)");
        }
    }

    private void ClearPrefs()
    {
        PlayerPrefs.DeleteKey(PrefsUsernameKey);
        PlayerPrefs.DeleteKey(PrefsTokenKey);
        PlayerPrefs.Save();
    }

    void EnsureSession()
    {
        if (RemoteAuthSession.instance != null)
            return;

        var go = new GameObject("RemoteAuthSession");
        DontDestroyOnLoad(go); // ← adiciona isso
        go.AddComponent<RemoteAuthSession>();
    }
}
