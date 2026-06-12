

using System;
using System.Collections.Generic;

namespace _3DstarMap
{
    public class Star
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Magnitude { get; set; }
        public string Spect { get; set; }

        public Star()
        {
            Id = 0;
            Name = "";
            Distance = 0.0;
            X = 0.0;
            Y = 0.0;
            Z = 0.0;
            Magnitude = 0.0;
            Spect = "";
        }

        public void SetID(int id)
        {
            Id = id;
        }

        public void SetNAME(string name)
        {
            Name = name;
        }

        public void SetDISTANCE(double distance)
        {
            Distance = distance;
        }

        public void SetX(double x)
        {
            X = x;
        }

        public void SetY(double y)
        {
            Y = y;
        }

        public void SetZ(double z)
        {
            Z = z;
        }

        public void SetMAGNITUDE(double magnitude)
        {
            Magnitude = magnitude;
        }

        public void SetSPECT(string spect)
        {
            Spect = spect;
        }
    }
}
