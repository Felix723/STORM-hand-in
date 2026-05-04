namespace Domain;

public enum ProcessCode : int //known processes aka machines making a part of the pipe
{
    None= 0,
    Carcass1 = 10,
    Carcass2 = 20,
    InnerLiner = 30,
    Pressure = 40,
    Tensile = 50,
    Outer = 60
}