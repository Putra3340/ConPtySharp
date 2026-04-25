using ConPtySharp.Session;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConPtySharp.Sessions
{
    public class ConPtySessionManager
    {
        private readonly List<ConPtySession> _sessions = new();

        public ConPtySession Create(string id, string cmd = "cmd.exe", int x = 120, int y = 30)
        {
            var session = new ConPtySession(id, cmd, x, y);
            _sessions.Add(session);
            return session;
        }
        public ConPtySession Get(string id)
        {
            var session = _sessions.Find(s => s.Id == id);
            if (session == null)
                throw new Exception($"Session with id {id} not found.");
            return session;
        }
        public void Remove(string id)
        {
            var session = Get(id);
            _sessions.Remove(session);
            session.Dispose();
        }
        public List<ConPtySession> GetAll()
        {
            return _sessions;
        }
    }
}
