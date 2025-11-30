using ConclusionConnector.Database;
using Microsoft.EntityFrameworkCore;

ConclusionDbContext db = new ConclusionDbContext();
//db.Cars.Add(new ConclusionConnector.Models.Car
//{
//    ReleaseDate = DateTime.Now,
//    TransportId = 2,
//});


//db.Transports.Add(new ConclusionConnector.Models.Transport
//{
//    ModelOfTransport = "Model345",
//    NameOfTransport = "3456",
//});

//db.SaveChanges();

var cars=db.Cars.Include(i=>i.Transport);

foreach (var car in cars)
{
    Console.WriteLine($"CarDate:{car.ReleaseDate};CarId:{car.Id}:NameOfTransport{car.Transport?.NameOfTransport};Model:{car.Transport?.ModelOfTransport}");
}