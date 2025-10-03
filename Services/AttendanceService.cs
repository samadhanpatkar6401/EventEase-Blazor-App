using EventEase.Models;

namespace EventEase.Services
{
    public class AttendanceService
    {
        private List<Registration> _registrations = new();
        private readonly Dictionary<int, int> _attendanceCount = new();

        public void RegisterForEvent(Registration registration)
        {
            registration.Id = _registrations.Count + 1;
            _registrations.Add(registration);
            
            if (!_attendanceCount.ContainsKey(registration.EventId))
                _attendanceCount[registration.EventId] = 0;
            
            _attendanceCount[registration.EventId]++;
        }

        public int GetAttendanceCount(int eventId) => 
            _attendanceCount.ContainsKey(eventId) ? _attendanceCount[eventId] : 0;

        public List<Registration> GetRegistrations() => _registrations;
    }
}