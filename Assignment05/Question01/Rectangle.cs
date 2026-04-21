using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Assignment05.Question01
{
    internal class Rectangle : IRectangle
    {
        public double Length { get; set; }
        public double width { get; set; }
        public double Area 
        {
            get 
            {
                return Length * width;
            }
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"\nRectangle info:\nLength = {Length}\tWidth = {width}\nArea = {Area}");
            
        }
    }
}
