using System;

namespace PISProgram
{
    public class Step
    {
        public string Description { get; }
        public int Term { get; }
        public string Unit { get; }
        public DateOnly EntryDate { get; }

        public Step(string description, DateOnly entryDate, int term, string unit)
        {
            Description = description;
            EntryDate = entryDate;
            Term = term;
            Unit = unit;
        }

        public DateOnly CalculateDeadline(DateOnly entryDate)
        {
            return Unit switch
            {
                "days" => entryDate.AddDays(Term),
                "months" => entryDate.AddMonths(Term),
                "years" => entryDate.AddYears(Term),
                _ => entryDate
            };
        }
    }
}