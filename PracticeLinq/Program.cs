using PracticeLinq;
var cities = new List<City>
{
    new City { Id = 1, Name = "New York" },
    new City { Id = 2, Name = "Los Angeles" },
    new City { Id = 3, Name = "Chicago" }
};
var people = new List<Person>
{
    new Person { Id = 1, Name = "Alice", Age = 30, CityId = 1 },
    new Person { Id = 2, Name = "Bob", Age = 25, CityId = 2 },
    new Person { Id = 3, Name = "Charlie", Age = 35, CityId = 1 },
    new Person { Id = 4, Name = "Diana", Age = 28, CityId = 3 }
};

// Task 2
var youngestInCities = people
    .GroupBy(p => p.CityId)
    .Select(g => g.OrderBy(p => p.Age).First())
    .ToList();

foreach (var person in youngestInCities)
{
    var cityName = cities.First(c => c.Id == person.CityId).Name;
    Console.WriteLine($"{person.Name} is the youngest in {cityName} at age {person.Age}");
}

// Task 3
var cityResidentWithAverage = cities
    .Select(x =>
        new
        {
            CityName = x.Name,
            Residents = people
                .Where(p => p.CityId == x.Id)
                .ToList(),
            AverageAge = people
                .Any(p => p.CityId == x.Id) 
                ? people
                    .Where(p => p.CityId == x.Id)
                    .Average(p => p.Age) 
                : 0
        });
foreach (var city in cityResidentWithAverage)
{
    Console.WriteLine($"City: {city.CityName}, Average Age: {city.AverageAge}");
    foreach (var resident in city.Residents)
    {
        Console.WriteLine($" - {resident.Name}, Age: {resident.Age}");
    }
}
    