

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
        /// <summary>
        /// Represents a star with its properties.
        /// </summary>
        public Star()
        {
            /// <summary>
            /// Unique identifier for the star.
            /// </summary>
            Id = 0;

            /// <summary>
            /// Name of the star.
            /// </summary>
            Name = "";

            /// <summary>
            /// Distance from Earth to the star in astronomical units (AU).
            /// </summary>
            Distance = 0.0;

            /// <summary>
            /// X-coordinate of the star's position in space.
            /// </summary>
            X = 0.0;

            /// <summary>
            /// Y-coordinate of the star's position in space.
            /// </summary>
            Y = 0.0;

            /// <summary>
            /// Z-coordinate of the star's position in space.
            /// </summary>
            Z = 0.0;

            /// <summary>
            /// Apparent magnitude of the star, which is a measure of its brightness.
            /// </summary>
            Magnitude = 0.0;

            /// <summary>
            /// Spectral type of the star (e.g., O, B, A, F, G, K, M).
            /// </summary>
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