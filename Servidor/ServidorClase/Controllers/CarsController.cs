using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ServidorClase.Database;
using ServidorClase.Database.Entities;
using ServidorClase.Database.Repositories;
using ServidorClase.Dtos;
using ServidorClase.Mappers;
using ServidorClase.Servicies;

namespace ServidorClase.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarsController : ControllerBase
{
    private readonly CarService _carService;
    private readonly CarMapper _carMapper;

    public CarsController(CarService carService, CarMapper carMapper)
    {
        _carService = carService;
        _carMapper = carMapper;
    }

    [HttpGet]
    public async Task<IEnumerable<CarDto>> GetAllCarsAsync()
    {
        IEnumerable<Car> allCars = await _carService.GetAllCarsAsync();

        return _carMapper.ToDto(allCars);
    }

    [HttpGet("{id}")]
    public async Task<CarDto?> GetCarAsync(int id)
    {
        Car? car = await _carService.GetCarAsync(id);
        CarDto? usecarDto = car is not null ? _carMapper.ToDto(car) : null;

        return usecarDto;
    }

    [HttpGet("byname/{name}")]
    public async Task<IEnumerable<CarDto>> GetAllCarsByNameAsync(string name)
    {
        IEnumerable<Car> allCars = await _carService.GetAllCarsByNameAsync(name);

        return _carMapper.ToDto(allCars);
    }

    [HttpPost]
    public async Task<ActionResult<Car>> AddCarAsync([FromBody] AddCarDto newCar)
    {
        Car car = await _carService.AddCarAsync(newCar);

        return Created($"cars/{car.Id}", car);
    }

    [HttpPut("{carId}/changeOwner/{nameOwner}")]
    public async Task<ActionResult> ChangeOwnerAsync(int carId, string nameOwner)
    {
        await _carService.ChangeOwnerAsync(carId, nameOwner);

        return Ok();
    }

    /*
    [HttpGet("{id}")]
    public Car? GetCar(int id)
    {
        return _dataBase.Cars.Find(id);
    }

    [HttpPost]
    public ActionResult<Car> AddCar([FromBody] Car newCar)
    {
        _dataBase.Cars.Add(newCar);
        _dataBase.SaveChanges();

        return Created($"cars/{newCar.Id}", newCar);
    }

    [HttpPut("{id}")]
    public ActionResult<Car> UpdateCar(int id, [FromBody] Car newCar)
    {
        newCar.Id = id;
        EntityEntry<Car> entry = _dataBase.Cars.Update(newCar);
        _dataBase.SaveChanges();

        return Ok(entry.Entity);
    }

    [HttpPut("{id}/name")]
    public ActionResult<Car> UpdateCarName(int id, [FromBody] Car newCar)
    {
        Car? car = _dataBase.Cars.Find(id);

        if (car is not null)
        {
            car.Name = newCar.Name;
            _dataBase.Cars.Update(car);
            _dataBase.SaveChanges();
        }        

        return NoContent();
    }


    [HttpDelete("{id}")]
    public ActionResult DeleteCar(int id)
    {
        Car car = new Car { Id = id, Name = string.Empty }; //;_dataBase.Cars.Find(id);
        _dataBase.Cars.Remove(car);
        _dataBase.SaveChanges();

        return NoContent();
    }*/
}
