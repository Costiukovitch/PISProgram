using System;
using System.Linq;

namespace PISProgram
{
    public class Rule
    {
        public string RuleId { get; }
        public string RouteType { get; }
        public string Condition { get; }
        public string Description { get; }
        public int Term { get; }
        public string Unit { get; }

        public Rule(string ruleId, string routeType, string condition, string description, int term, string unit)
        {
            RuleId = ruleId;
            RouteType = routeType;
            Condition = condition;
            Description = description;
            Term = term;
            Unit = unit;
        }

        public bool CheckRule(UserProfile userProfile)
        {
            // Проверяем, применимо ли правило к профилю
            if (RouteType == "patent")
            {
                string[] countries = { "Азербайджан", "Таджикистан", "Узбекистан", "Молдова", "Украина" };
                return countries.Contains(userProfile.Citizenship) && !userProfile.Vks && !userProfile.Resettler;
            }
            else if (RouteType == "employment")
            {
                // ВКС
                return userProfile.Vks;
            }

            return false;
        }

        public Step CreateStep(DateOnly entryDate)
        {
            return new Step(Description, entryDate, Term, Unit);
        }
    }
}