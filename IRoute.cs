namespace PISProgram
{
    public interface IRoute
    {
        Step[] CreateSteps(Rule[] matchedRules);
    }
}