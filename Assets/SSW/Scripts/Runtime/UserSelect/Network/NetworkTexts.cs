namespace SSW.UserSelect
{
    internal static class NetworkTexts
    {
        public static string Danger(int level)
        {
            return string.Format(Mal.danger, new string('★', level) + new string('☆', 4 - level));
        }
    }
}
