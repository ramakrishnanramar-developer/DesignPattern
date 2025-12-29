using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public interface IChatMediator
    {
        void Send(string msg, User user);
    }

    public class ChatMediator : IChatMediator
    {
        public void Send(string msg, User user)
            => Console.WriteLine($"{user.Name} → {msg}");
    }

    public class User
    {
        public string Name;
        private IChatMediator mediator;
        public User(string name, IChatMediator med)
        {
            Name = name; mediator = med;
        }
        public void Send(string msg) => mediator.Send(msg, this);
    }

}
