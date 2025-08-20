using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.First_Project
{
    internal class _3DPoint : ICloneable
    {
        #region Properties
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        #endregion

        #region Constructors
        public _3DPoint() { }
        public _3DPoint(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public static bool operator ==(_3DPoint p1, _3DPoint p2)
        {
            if (ReferenceEquals(p1, p2)) return true;
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null)) return false;
            return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
        }
        public static bool operator !=(_3DPoint p1, _3DPoint p2)
        {
            return !(p1 == p2);
        }

        public static _3DPoint[] SortPoints(_3DPoint[] points)
        {
            return points.OrderBy(p => p.X).ThenBy(p => p.Y).ToArray();
        }

       

        public override bool Equals(object? obj)
        {
            if (obj is _3DPoint other)
            {
                return X == other.X && Y == other.Y && Z == other.Z;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public object Clone()
        {
            return new _3DPoint(
                X = this.X, 
                Y = this.Y, 
                Z = this.Z);
        }
        #endregion
    }
    }
