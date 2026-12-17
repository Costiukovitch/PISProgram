using System.Collections.Generic;
using System.Linq;

namespace PISProgram
{
    public class Service
    {
        // Строит дорожную карту на основе профиля пользовател
        public Map BuildRoadMap(UserProfile profile)
        {
            if (profile == null) return null;

            // Получаем все правила из хранилища
            Rule[] allRules = RuleContainer.GetRules();

            // Фильтруем правила, которые подходят данному пользователю
            List<Rule> matchedRules = new List<Rule>();
            foreach (Rule rule in allRules)
            {
                if (rule.CheckRule(profile))
                {
                    matchedRules.Add(rule);
                }
            }

            // Если не подошло ни одно правило
            if (matchedRules.Count == 0)
            {
                return null;
            }

            // Определяем тип маршрута по первому подходящему правилу
            string routeType = matchedRules[0].RouteType;

            // Создаем нужный маршрут и генерируем шаги
            IRoute route;
            if (routeType == "patent")
            {
                route = new Patent(profile.EntryDate);
            }
            else if (routeType == "employment")
            {
                route = new EmploymentContract(profile.EntryDate);
            }
            else
            {
                return null; // Неизвестный тип маршрута
            }

            Step[] steps = route.CreateSteps(matchedRules.ToArray());

            // Создаем и заполняем карту
            Map map = new Map(profile.EntryDate);
            map.CreateMap(steps);

            return map;
        }

        // Возвращает готовые строки для отображения во View
        public List<string> GetFormattedRoadMap(UserProfile profile)
        {
            Map map = BuildRoadMap(profile);

            if (map == null)
            {
                return new List<string> { "Для данного профиля маршрут не найден." };
            }

            return map.GetFormattedSteps();
        }
    }
}