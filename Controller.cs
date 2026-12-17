using System.Collections.Generic;

namespace PISProgram
{
    public class Controller
    {
        private readonly IView _view;
        private readonly Service _service;

        // Конструктор принимает интерфейс View и создает Service
        public Controller(IView view)
        {
            _view = view;
            _service = new Service();
        }

        // Открывает форму профиля (очищает экран)
        public void OpenProfile()
        {
            _view.ClearScreen();
        }

        // Принимает заполненный профиль, проверяет и сохраняет
        public void FillProfileFields(UserProfile userProfile)
        {
            if (CheckProfileFields(userProfile))
            {
                // Сохраняем в контейнер
                ProfileContainer.SaveProfile(userProfile);
                // Показываем профиль на экране
                _view.DisplayProfile(userProfile);
            }
            else
            {
                _view.ShowError("Ошибка: Заполните ФИО и Гражданство!");
            }
        }

        // Показывает профиль
        public void ShowProfile(UserProfile userProfile)
        {
            if (userProfile != null)
            {
                _view.DisplayProfile(userProfile);
            }
            else
            {
                _view.ShowError("Профиль не найден. Сначала заполните анкету.");
            }
        }

        // Закрывает/очищает профиль
        public void CloseProfile()
        {
            _view.ClearScreen();
        }

        // Строит и показывает дорожную карту
        public void OpenRoadMap(UserProfile userProfile)
        {
            if (userProfile == null)
            {
                _view.ShowError("Сначала заполните и сохраните профиль!");
                return;
            }

            // Отправляет сервису
            List<string> steps = _service.GetFormattedRoadMap(userProfile);

            // Передаем результат во View
            _view.DisplayRoadMap(steps);
        }

        // Показывает ошибку
        public void ShowError(string message)
        {
            _view.ShowError(message);
        }

        // Валидация полей профиля
        public static bool CheckProfileFields(UserProfile userProfile)
        {
            if (userProfile == null) return false;

            // Проверяем обязательные поля
            if (string.IsNullOrWhiteSpace(userProfile.Fio) ||
                string.IsNullOrWhiteSpace(userProfile.Citizenship))
            {
                return false;
            }

            return true;
        }
    }
}