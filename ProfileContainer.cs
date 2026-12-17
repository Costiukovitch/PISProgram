using System.Collections.Generic;
using System.Linq;

namespace PISProgram
{
    public static class ProfileContainer
    {
        private static readonly List<UserProfile> _profiles = new List<UserProfile>();

        public static void AddProfile(UserProfile userProfile)
        {
            // Если профиль с таким ID уже есть, заменяем его
            _profiles.RemoveAll(p => p.UserId == userProfile.UserId);
            _profiles.Add(userProfile);
        }

        public static UserProfile GetProfile(string userId)
        {
            // Ищем профиль по userId
            return _profiles.FirstOrDefault(p => p.UserId == userId);
        }

        // Валидация без вызова контроллера
        public static bool SaveProfile(UserProfile userProfile)
        {
            if (userProfile == null || string.IsNullOrEmpty(userProfile.Fio) || string.IsNullOrEmpty(userProfile.Citizenship))
                return false;

            AddProfile(userProfile);
            return true;
        }
    }
}