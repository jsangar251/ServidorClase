namespace ServidorClase.Dtos;

public class CarDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }

    public UserDto? Owner { get; set; }
}
