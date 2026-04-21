using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question01
{
    internal interface IRectangle : IShape
    {
        public double Length { get; set; }
        public double width { get; set; }
    }
}
