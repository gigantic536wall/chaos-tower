namespace YG
{
    // The one field our game adds to PluginYG2's save class: the whole save envelope as a string
    // (SaveService owns the format; the plugin only carries it to Yandex player data).
    public partial class SavesYG
    {
        public string chaosTowerSave;
    }
}
