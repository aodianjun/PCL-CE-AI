namespace PCL;

public static partial class InstanceList
{
    public const int McInstanceCacheVersion = 31;

    private static object? _mcInstanceSelectedMcInstanceSelectedLast = 0;

    /// <summary>
    ///     当前文件夹的全部实例：收藏在前，错误与隐藏的在后。
    /// </summary>
    public static IReadOnlyList<McInstance> Instances { get; private set; } = [];

    /// <summary>
    ///     当前的 Minecraft 版本。
    /// </summary>
    public static McInstance? McMcInstanceSelected
    {
        get;
        set
        {
            if (ReferenceEquals(_mcInstanceSelectedMcInstanceSelectedLast, value))
                return;

            field = value;
            LauncherState.SelectedInstance = value;
            LauncherState.NotifyInstanceSelectionChanged(value);
            _mcInstanceSelectedMcInstanceSelectedLast = value;

            // 同步写入 Minecraft 目录的 PCL.ini，保证下次启动恢复同一个实例。
            if (value is not null)
            {
                try
                {
                    var root = System.IO.Path.GetFullPath(
                        System.IO.Path.Combine(value.PathInstance, "..", ".."));
                    PCL.Core.IO.Ini.Write(
                        System.IO.Path.Combine(root, "PCL.ini"),
                        "Version",
                        value.Name);
                }
                catch (System.Exception)
                {
                    // 忽略持久化失败。
                }
            }
        }
    }
}
