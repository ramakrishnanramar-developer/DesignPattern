using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural.Proxy
{
    public interface IVideo
    {
        void Play();
    }
    public class RealVideo : IVideo
    {
        private string _fileName;
        public RealVideo(string fileName)
        {
            _fileName = fileName;
        }
        public void Play()
        {
            Console.WriteLine($"Playing video: {_fileName}");
        }
    }
    public class ProxyVideo : IVideo
    {
        private string _fileName;
        private RealVideo _realVideo;

        public ProxyVideo(string fileName)
        {
            _fileName = fileName;
        }
        public void Play()
        {
            if (_realVideo == null)
            {
                _realVideo = new RealVideo(_fileName);
            }
            Console.WriteLine("Proxy started!");
            _realVideo.Play();
        }
    }
}
