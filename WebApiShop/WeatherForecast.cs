<<<<<<< HEAD
﻿namespace Enteties
=======
namespace WebApiShop
>>>>>>> 2af8f0e94e341ff55e70c5581ac1443b7ee5b926
{
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }
}
