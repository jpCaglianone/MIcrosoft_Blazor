namespace EventEase.Services;

public class AttendanceService
{
    private readonly Dictionary<int, List<string>> _attendance = new();

    public void Register(int eventId, string userName)
    {
        if (!_attendance.ContainsKey(eventId))
            _attendance[eventId] = new List<string>();

        _attendance[eventId].Add(userName);
    }

    public int GetAttendanceCount(int eventId)
    {
        if (_attendance.ContainsKey(eventId))
            return _attendance[eventId].Count;

        return 0;
    }
}