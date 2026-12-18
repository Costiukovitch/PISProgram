using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PISProgram
{
    public partial class MainWindow : Window, IView
    {
        private Controller _controller;
        private UserProfile _currentProfile; // Храним текущий профиль в памяти окна

        public MainWindow()
        {
            InitializeComponent();

            // Создаем контроллер и передаем ему само окно
            _controller = new Controller(this);

            // Устанавливаем дату въезда по умолчанию (сегодня)
            DpEntryDate.SelectedDate = DateTime.Today;
        }

        // Методы интерфейса IView (реализация)

        public void DisplayProfile(UserProfile profile)
        {
            // Можно вывести в статус-бар или просто показать уведомление
            MessageBox.Show($"Профиль успешно сохранен!\nФИО: {profile.Fio}\nГражданство: {profile.Citizenship}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void DisplayRoadMap(List<string> formattedSteps)
        {
            // Очищаем список и добавляем новые шаги
            LstRoadMap.Items.Clear();
            foreach (string step in formattedSteps)
            {
                LstRoadMap.Items.Add(step);
            }
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ClearScreen()
        {
            TxtFio.Clear();
            TxtCitizenship.Clear();
            ChkVks.IsChecked = false;
            ChkResettler.IsChecked = false;
            LstRoadMap.Items.Clear();
        }

        // Обработчики кнопок (View -> Controller)

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Считываем данные из UI
            string fio = TxtFio.Text;
            string citizenship = TxtCitizenship.Text;
            bool vks = ChkVks.IsChecked == true;
            bool resettler = ChkResettler.IsChecked == true;
            int _userCounter = 0;
            string userId = $"User{_userCounter++}";

            DateOnly entryDate = DateOnly.FromDateTime(DpEntryDate.SelectedDate ?? DateTime.Today);

            // Создаем объект модели
            _currentProfile = new UserProfile(userId, fio, entryDate, citizenship, vks, resettler);

            // Передаем в Controller
            _controller.FillProfileFields(_currentProfile);
        }

        private void BtnMap_Click(object sender, RoutedEventArgs e)
        {
            // Передаем текущий профиль в контроллер для построения карты
            _controller.OpenRoadMap(_currentProfile);
        }
    }
}