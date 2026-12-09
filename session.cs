namespace CycleCare;

static class Session
{
    public static string UserName = "";
    public static string FilePath(string prefix)
    {
        string safe = UserName;
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safe = safe.Replace(c, '_');
        }
        return Path.Combine(Application.StartupPath, prefix + "_" + safe + ".txt");
    }
}