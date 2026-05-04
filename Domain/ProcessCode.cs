namespace Domain;

public enum ProcessCode : int //known processes aka machines making a part of the pipe
{
    None= 0,
    Carcass = 10,
    Inner = 20,
    Mounting = 30,
    Pressure = 40,
    Tensile = 50
}