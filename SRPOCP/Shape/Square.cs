using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Shape
{
    public class Square: IShape
    {
        public double SideLength { get; set; }
        public Square(double sideLength)
        {
            SideLength = sideLength;
        }
        public double Area()
        {
            return SideLength * SideLength;
        }
    }  
}
