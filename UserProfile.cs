using System;

namespace PISProgram
{
    // Просто конструктор
    public class UserProfile(string userId, string fio, DateOnly entryDate, string citizenship, bool vks, bool resettler)
    {
        public string UserId { get; } = userId;
        public string Fio { get; } = fio;
        public DateOnly EntryDate { get; } = entryDate;
        public string Citizenship { get; } = citizenship;
        public bool Vks { get; } = vks;
        public bool Resettler { get; } = resettler;
    }
}