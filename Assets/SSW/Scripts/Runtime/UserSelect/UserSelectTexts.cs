namespace SSW.UserSelect
{
    internal static class UserSelectTexts
    {
        public static string Status(bool unlocked, bool captured, int cleared)
        {
            if (captured)
            {
                return Mal.captured;
            }

            return unlocked ? string.Format(Mal.nodeprog, cleared, TeacherComputers.StagesPerComputer) : Mal.locked;
        }

        public static string LockedHint(ComputerProgress progress, int index)
        {
            return index == 0 ? Mal.tutofirst : string.Format(Mal.needfirst, progress.Computer(index - 1).Name);
        }
    }
}
