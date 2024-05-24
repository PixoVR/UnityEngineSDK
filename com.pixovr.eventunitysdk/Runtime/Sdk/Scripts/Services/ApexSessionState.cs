using System;

namespace PixoVR.Event
{
    public class ApexSessionState
    {
        public bool IsLoggedIn { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }
        
        public int MinimumPassingScore { get; set; }

        public DateTime StartTime { get; set; }

        public bool LoggedFromHub { get; set; }
    }
}