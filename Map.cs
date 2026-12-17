using System;
using System.Collections.Generic;

namespace PISProgram
{
    public class Map
    {
        public DateOnly StartDate { get; }
        public List<Step> Steps { get; } = new List<Step>();

        public Map(DateOnly startDate)
        {
            StartDate = startDate;
        }

        public void CreateMap(Step[] steps)
        {
            Steps.Clear();
            Steps.AddRange(steps);
        }

        // Возвращает отформатированные строки для UI
        public List<string> GetFormattedSteps()
        {
            List<string> result = new List<string>();
            foreach (Step step in Steps)
            {
                DateOnly deadline = step.CalculateDeadline(StartDate);
                result.Add($"{step.Description} — срок до: {deadline:dd.MM.yyyy}");
            }
            return result;
        }
    }
}