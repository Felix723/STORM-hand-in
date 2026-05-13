namespace Domain;
/// <summary>
/// Determines order of processes recieved as string,
/// Then the order is determined by EnumNameComparere in the <see cref='./EnumNameComparer.cs'/>
/// </summary>
public enum ProcessCode : int 
{
    None= 0,
    Carcass = 10,
    Inner = 20,
    Pressure = 30,
    Tensile = 40,
    Insulation = 50,
    FirstOuterSheath = 60,
    SecondOuterSheath= 70,
}