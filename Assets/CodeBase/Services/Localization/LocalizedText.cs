using CodeBase.Data.Settings;

namespace CodeBase.Services.Localization
{
    // One phrase in every language the game supports.
    public sealed class LocalizedText
    {
        private readonly string _ru;
        private readonly string _en;
        private readonly string _tr;

        public LocalizedText(string ru, string en, string tr)
        {
            _ru = ru;
            _en = en;
            _tr = tr;
        }

        public string Get(Language language) =>
            language switch
            {
                Language.RU => _ru,
                Language.TR => _tr,
                _ => _en
            };
    }
}
