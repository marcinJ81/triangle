using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Triangle3.Figures
{
    public class Circle : AClassNameAttribute<Circle>, IClonableFigure
    {
        private const double Pi = 3.14;
        private string Uuid { get; set; }
        public double Radius { get; private set; }
        public string Name { get; private set; }

        public Circle(double radius, string circleName)
            :base()
        {
            Radius = radius;
            this.Uuid = base.Uuid;
            Name = circleName;
        }

        public double Area()
        {
            return Pi * (Radius * Radius);
        }

        IFigure IClonableFigure.Clone()
        {
            return Clone();
        }

        private Circle Clone()
        {
            return new Circle(this.Radius, this.Name);
        }
    }
}
