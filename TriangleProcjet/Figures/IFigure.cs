using System;
using System.Collections.Generic;
using System.Text;

namespace Triangle3.Figures
{
    // Bazowy interfejs - zawiera to co ZAWSZE jest potrzebne w każdej figurze
    public interface IFigure
    {
        string Name { get; }
        double Area();
    }

    // Interfejs dla klonowania - dziedziczy po IFigure i dodaje funkcjonalność Clone
    public interface IClonableFigure : IFigure
    {
        IFigure Clone();
    }

    // Ogólny interfejs Prototype (może być używany przez inne klasy, nie tylko figury)
    public interface IPrototype<T>
    {
        T Clone();
    }
}
