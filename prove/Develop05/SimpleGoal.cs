class SimpleGoal: BaseGoal
{
    public SimpleGoal(String name, string description, int points, bool complete, string goalType)
    :base(name, description, points, complete, goalType)
    {
        
    }
    public SimpleGoal(): base("SimpleGoal")
    {
        
    }

    public override int RecordEvent()
    {
        return 0;
    }
}