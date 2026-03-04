namespace Gsc.Language.Helpers
{
    public class Normalizer
    {
        public static string NormalizeKey(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";

            name = new string([.. name.Where(c => !char.IsWhiteSpace(c))]);
            name = name.Replace("(", "").Replace(")", "");
            name = name.Replace("/", "\\");
            return name.ToLowerInvariant();
        }

        public static string GetFunctionName(string name)
        {
            return name.Split("::").Last();
        }
    }
}
