using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public interface ICommand
    {
        void Execute();
    }
    public class SolarPlant
    {
        public void Start()
        {
            Console.WriteLine("Solar Plant Started");
        }

        public void Stop()
        {
            Console.WriteLine("Solar Plant Stopped");
        }
    }
    public class StartGenerationCommand : ICommand
    {
        private SolarPlant _plant;

        public StartGenerationCommand(SolarPlant plant)
        {
            _plant = plant;
        }

        public void Execute()
        {
            _plant.Start();
        }
    }

    public class StopGenerationCommand : ICommand
    {
        private SolarPlant _plant;

        public StopGenerationCommand(SolarPlant plant)
        {
            _plant = plant;
        }

        public void Execute()
        {
            _plant.Stop();
        }
    }

    public class GridControlPanel
    {
        private ICommand _command;

        public void SetCommand(ICommand command)
        {
            _command = command;
        }

        public void ExecuteCommand()
        {
            _command.Execute();
        }
    }



}
