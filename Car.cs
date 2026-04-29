namespace knightmoves;

public class Car : IEquatable<Car>
{
    public string Make {get;}
    public string Model {get;}

    public Car(string make, string model)
    {
        Make = make;
        Model = model;
    }

    public bool Equals(Car? other)
    {
        if (ReferenceEquals(null, other))
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Make == other.Make && Model == other.Model;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Car);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Make, Model);
    }
}
