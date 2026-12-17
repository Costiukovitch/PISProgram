using System.Windows;

namespace PISProgram
{
    public partial class App : Application
    {
        // Переопределяем метод запуска приложения
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Заполняем контейнер правил до того, как пользователь начнет работать
            RuleContainer.InitializeRules();
        }
    }
}