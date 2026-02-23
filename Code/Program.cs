/*
У меня есть данные Глубина - температура
0,43 - t1
1,25 - t2...

Мне нужно каким-то образом получить данные
0 - t1
0,5 - t2
1 - t3
1,5 - t4
...

Такую проблему можно решить с помощью интерполяции:

Отсортируйте исходные данные по глубине

Для каждой нужной глубины:

Если есть точное совпадение — берем соответствующую температуру

Если глубина меньше минимальной измеренной — можно взять первое значение или экстраполировать

Если глубина между двумя измерениями — используем линейную интерполяцию:
t = t1 + (t2 - t1) * (x - x1) / (x2 - x1)
x - нужная  глубина
x1, x2 — ближайшие измеренные глубины
t1, t2 — соответствующие температуры

Если глубина больше максимальной измеренной — берем последнее значение или экстраполируем
*/

using Code;
using ScottPlot;

// Температура \\
var temperature = ReadExcelHelper.ReadTemperature("tem.xlsx");
var interpolatedTemperature = Interpolator.InterpolateData(temperature.ToList(),
    (d, t) => new() { Depth = d, Temperature = t },
    d => d.Temperature!.Value);

var p = new Plot()
    .AddScatter(
    temperature.Select(x => x.Temperature!.Value).ToArray(),
    temperature.Select(x => -x.Depth).ToArray(),
    Colors.Blue,
"Из файла")
    .AddScatter(
    interpolatedTemperature.Select(x => x.Temperature!.Value).ToArray(),
    interpolatedTemperature.Select(x => -x.Depth).ToArray(),
Colors.Red,
"Интерполированное")
    .AddAxisText(
    "Температура",
    "Глубина",
    "График зависимость температуры от глубины")
    .SaveAndOpen("t1.png");

// Солёность \\
var salinity = ReadExcelHelper.ReadSalinity("sol.xlsx");
var interpolatedSalinity = Interpolator.InterpolateData(salinity.ToList(),
    (d, s) => new() { Depth = d, Salinity = s },
    d => d.Salinity!.Value);

var p1 = new Plot()
    .AddScatter(
    salinity.Select(x => x.Salinity!.Value).ToArray(),
    salinity.Select(x => -x.Depth).ToArray(),
    Colors.Blue,
"Из файла")
    .AddScatter(
    interpolatedSalinity.Select(x => x.Salinity!.Value).ToArray(),
    interpolatedSalinity.Select(x => -x.Depth).ToArray(),
Colors.Red,
"Интерполированное")
    .AddAxisText(
    "Солёность",
    "Глубина",
    "График зависимость солёности от глубины")
    .SaveAndOpen("s1.png");

// Группировка данных темппературы и солёности
interpolatedTemperature.AddRange(interpolatedSalinity);
var groupedData = 
    interpolatedTemperature
    .GroupBy(x => x.Depth)
    .Select(x => new Data()
    {
        Depth = x.Key,
        Salinity = x.SingleOrDefault(x => x.Salinity != null)?.Salinity,
        Temperature = x.SingleOrDefault(x => x.Temperature != null)?.Temperature,
    })
    .ToList();

Console.WriteLine(groupedData.Count);

Func<Data, Data> simplifiedDensityFunc = d => 
{
    d.SimplifiedDensity = 1000.0f * (1.0f - 1.5f * 0.0001f * d.Temperature!.Value);
    return d;
};

Func<Data, Data> boussinesqDensityFunc = d =>
{
    d.BoussinesqDensity = 1025.41f * (0.97529f + (-0.00317f) * (d.Temperature / 17.5f) + 0.02737f * (d.Salinity / 35.0f));
    return d;
};

Func<Data, Data> mamayevDensityFunc = d => 
{
    d.MamayevDensity = 1000.0f + (28.14f - 0.0735f * d.Temperature - 0.00469f * d.Temperature * d.Temperature + (0.802f - 0.002f * d.Temperature) * (d.Salinity - 35.0f));
    return d;
};

var countedDensity = groupedData
    .Select(simplifiedDensityFunc)
    .Select(boussinesqDensityFunc)
    .Select(mamayevDensityFunc)
    .ToList();

var depth = groupedData.Select(x => -x.Depth).ToArray();

// Формула плотности равномерно соленой воды.
var p2 = new Plot()
    .AddScatter(
    countedDensity.Select(x => x.Temperature!.Value).ToArray(),
    countedDensity.Select(x => x.SimplifiedDensity!.Value).ToArray(),
    Colors.Blue,
    "Плотность")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 1. Формула плотности равномерно соленой воды.")
    .SaveAndOpen("simplified_density.png");

// Формула Буссинеска
var p3 = new Plot()
    .AddScatter(
    countedDensity.Select(x => x.Temperature!.Value).ToArray(),
    countedDensity.Select(x => x.BoussinesqDensity!.Value).ToArray(),
    Colors.Blue,
    $"Плотность по формуле Буссинеска")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 2. Формула Буссинеска.")
    .SaveAndOpen("boussinesq_density.png");

// Формула Мамаева.
var p4 = new Plot()
    .AddScatter(
    countedDensity.Select(x => x.Temperature!.Value).ToArray(),
    countedDensity.Select(x => x.MamayevDensity!.Value).ToArray(),
    Colors.Blue,
    $"Плотность по формуле Мамаева")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 3. Формула Мамаева.")
    .SaveAndOpen("mamaev_density.png");

// Общий график плотность/глубина
var p5 = new Plot()
    .AddScatter(
    countedDensity.Select(x => x.BoussinesqDensity!.Value).ToArray(),
    depth,
    Colors.Red,
    $"Плотность по формуле Буссинеска")
    .AddScatter(
    countedDensity.Select(x => x.MamayevDensity!.Value).ToArray(),
    depth,
    Colors.Blue,
    $"Плотность по формуле Мамаева")
    .AddScatter(
    countedDensity.Select(x => x.SimplifiedDensity!.Value).ToArray(),
    depth,
    Colors.Green,
    "Плотность по формуле плотности равномерно соленой воды")
    .AddAxisText(
    "Плотность (кг/м³)",
    "Глубина (м)",
    "График 4. Профили плотности.")
    .SaveAndOpen("total_density.png");

Console.WriteLine("End");