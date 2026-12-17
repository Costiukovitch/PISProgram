using System.Collections.Generic;

namespace PISProgram
{
    public class EmploymentContract : IRoute
    {
        private readonly DateOnly _contractDate;

        public EmploymentContract(DateOnly contractDate)
        {
            _contractDate = contractDate;
        }

        public Step[] CreateSteps(Rule[] matchedRules)
        {
            List<Step> steps = new List<Step>();
            foreach (Rule rule in matchedRules)
            {
                steps.Add(rule.CreateStep(_contractDate));
            }
            return steps.ToArray();
        }
    }
}