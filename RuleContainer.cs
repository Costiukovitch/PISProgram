using System.Collections.Generic;

namespace PISProgram
{
    public static class RuleContainer
    {
        private static readonly List<Rule> _rules = new List<Rule>();

        public static Rule[] GetRules()
        {
            return _rules.ToArray();
        }

        public static void AddRule(Rule rule)
        {
            _rules.Add(rule);
        }

        // Метод для инициализации правил до запуска
        public static void InitializeRules()
        {
            _rules.Clear();

            // Патент
            AddRule(new Rule(
                "R1",
                "patent",
                "Граждане стран СНГ без статуса ВКС",
                "Подать заявление на оформление патента",
                30,
                "days"
            ));

            AddRule(new Rule(
                "R2",
                "patent",
                "Оформление патента",
                "Получить готовый патент на работу",
                15,
                "days"
            ));

            // Договор
            AddRule(new Rule(
                "R3",
                "employment",
                "Трудоустройство ВКС",
                "Заключить трудовой договор или договор ГПХ",
                2,
                "months"
            ));

            AddRule(new Rule(
                "R4",
                "employment",
                "Уведомление МВД",
                "Работодатель подает уведомление о заключении договора",
                3,
                "days"
            ));
        }
    }
}