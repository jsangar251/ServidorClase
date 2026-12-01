using ServidorClase.Database.Entities;
using ServidorClase.Dtos;

namespace ServidorClase.Mappers;

public class CarMapper
{
    private readonly UserMapper _userMapper;

    public CarMapper(UserMapper userMapper)
    {
        _userMapper = userMapper;
    }

    public CarDto ToDto(Car car)
    {
        UserDto? ownerDto;

        if (car.Owner is not null)
            ownerDto = _userMapper.ToDto(car.Owner);
        else
            ownerDto = null;

        return new CarDto
        {
            Id = car.Id,
            Name = car.Name,
            Price = car.Price,
            Owner = ownerDto//car.Owner is not null ? _userMapper.ToDto(car.Owner) : null
        };
    }

    public IEnumerable<CarDto> ToDto(IEnumerable<Car> cars)
    {
       /* List<CarDto> result = [];

        foreach (Car car in cars)
        {
            result.Add(ToDto(car));
        }

        return result;*/
        return cars.Select(ToDto);
    }
}
