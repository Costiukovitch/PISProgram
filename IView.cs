using System.Collections.Generic;

namespace PISProgram
{
    public interface IView
    {
        // Отобразить данные профиля
        void DisplayProfile(UserProfile profile);

        // Отобразить дорожную карту (список шагов)
        void DisplayRoadMap(List<string> formattedSteps);

        // Показать ошибку
        void ShowError(string message);

        // Очистить экран/форму
        void ClearScreen();
    }
}