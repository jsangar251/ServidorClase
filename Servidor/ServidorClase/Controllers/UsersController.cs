using Microsoft.AspNetCore.Mvc;
using ServidorClase.Database;
using ServidorClase.Database.Entities;
using ServidorClase.Database.Repositories;
using ServidorClase.Dtos;
using ServidorClase.Mappers;
using ServidorClase.Servicies;

namespace ServidorClase.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly UserMapper _userMapper;

    public UsersController(UserService userService, UserMapper userMapper)
    {
        _userService = userService;
        _userMapper = userMapper;
    }

    [HttpGet]
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        IEnumerable<User> users = await _userService.GetAllUsersAsync();

        return _userMapper.ToDto(users);
    }

    [HttpGet("{id}")]
    public async Task<UserDto?> GetUserAsync(int id)
    {
        User? user = await _userService.GetUserAsync(id);
        UserDto? userDto = user is not null ? _userMapper.ToDto(user) : null;
        /*
        if (user is not null)
        {
            userDto = _userMapper.ToDto(user);
        } 
        else
        {
            userDto = null;
        }*/

        return userDto;
    }

    /*
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        User user = new User
        {
            Id = id,
            Name = string.Empty,
            Email = string.Empty,
            Password = string.Empty
        };

        _userRepository.Users.Remove(user);
        _userRepository.SaveChanges();

        return NoContent();
    }*/
}
