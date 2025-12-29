using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public abstract class DataExporter
    {
        public void Export()
        {
            Connect();
            Fetch();
            Save();
        }
        protected abstract void Connect();
        protected abstract void Fetch();
        protected abstract void Save();
    }

    public class SqlExporter : DataExporter
    {
        protected override void Connect() => Console.WriteLine("SQL Connected");
        protected override void Fetch() => Console.WriteLine("SQL Fetched");
        protected override void Save() => Console.WriteLine("Saved to File");
    }

}
