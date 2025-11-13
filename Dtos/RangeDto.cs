namespace RealTimeCollaborativeApp.Dtos;

public class RangeDto<T> where T : struct, IComparable<T>
{
    public T? From { get; set; }
    public T? To { get; set; }

    public bool IsValid()
    {
        if (From.HasValue && To.HasValue)
            return From.Value.CompareTo(To.Value) <= 0;
        return true; // valid if one side is null (open-ended range)
    }
}

