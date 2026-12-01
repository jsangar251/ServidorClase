using ServidorClase.Database.Entities;
using ServidorClase.Dtos;

namespace ServidorClase.Mappers;

public class UserMapper
{
    public UserDto ToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }

    public IEnumerable<UserDto> ToDto(IEnumerable<User> users)
    {
        List<UserDto> result = [];

        foreach (User user in users)
        {
            result.Add(ToDto(user));
        }

        return result;
        return users.Select(ToDto);
    }
}
