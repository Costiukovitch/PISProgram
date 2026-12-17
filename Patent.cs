using System.Collections.Generic;

namespace PISProgram
{
    public class Patent : IRoute
    {
        private readonly DateOnly _patentDate;

        public Patent(DateOnly patentDate)
        {
            _patentDate = patentDate;
        }

        public Step[] CreateSteps(Rule[] matchedRules)
        {
            List<Step> steps = new List<Step>();
            foreach (Rule rule in matchedRules)
            {
                steps.Add(rule.CreateStep(_patentDate));
            }
            return steps.ToArray();
        }
    }
}