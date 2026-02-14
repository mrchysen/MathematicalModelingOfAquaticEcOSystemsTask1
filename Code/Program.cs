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

Func<Data, Data> freshwaterDensityFunc = d => 
{
    d.FreshwaterDensity = 1.0f * (1.0f - 1.5f * 0.0001f * d.Temperature!.Value);
    return d;
};

Func<float, float, float> boussinesqDensityFunc = (t, s) =>
{
    return 1025.41f * (0.97529f + (-0.00317f) * (t / 17.5f) + 0.02737f * (s  / 35.0f));
};

Func<float, float, float> mamayevDensityFunc = (t, s) => 
{
    return (1000.0f +(28.14f - 0.0735f * t - 0.00469f * t * t + (0.802f - 0.002f * t) *(s - 35.0f)));
};

var counted = groupedData
    .Select(freshwaterDensityFunc)
    .ToList();

// Формула плотности равномерно соленой воды.
var p2 = new Plot()
    .AddScatter(
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => x.FreshwaterDensity!.Value).ToArray(),
    Colors.Blue,
    "Плотность")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 1. Формула плотности равномерно соленой воды.")
    .SaveAndOpen("fr_density.png");

var salinityProfile = (float[])[
    groupedData.SingleOrDefault(x => x.Depth == 5.0f)!.Salinity!.Value,
    groupedData.SingleOrDefault(x => x.Depth == 10.0f)!.Salinity!.Value,
    groupedData.SingleOrDefault(x => x.Depth == 15.0f)!.Salinity!.Value
];

// Формула Буссинеска
var p3 = new Plot()
    .AddScatter( // При солёности на глубине 5м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => boussinesqDensityFunc(x.Temperature!.Value, salinityProfile[0])).ToArray(),
    Colors.Blue,
    $"Плотность при S = {salinityProfile[0]} (5м)")
    .AddScatter( // При солёности на глубине 10м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => boussinesqDensityFunc(x.Temperature!.Value, salinityProfile[1])).ToArray(),
    Colors.Red,
    $"Плотность при S = {salinityProfile[1]} (10м)")
    .AddScatter( // При солёности на глубине 15м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => boussinesqDensityFunc(x.Temperature!.Value, salinityProfile[2])).ToArray(),
    Colors.Red,
    $"Плотность при S = {salinityProfile[2]} (15м)")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 2. Формула Буссинеска.")
    .SaveAndOpen("boussinesq_density.png");

// Формула Мамаева.
var p4 = new Plot()
    .AddScatter( // При солёности на глубине 5м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => mamayevDensityFunc(x.Temperature!.Value, salinityProfile[0])).ToArray(),
    Colors.Blue,
    $"Плотность при S = {salinityProfile[0]} (5м)")
    .AddScatter( // При солёности на глубине 10м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => mamayevDensityFunc(x.Temperature!.Value, salinityProfile[1])).ToArray(),
    Colors.Red,
    $"Плотность при S = {salinityProfile[1]} (10м)")
    .AddScatter( // При солёности на глубине 15м
    counted.Select(x => x.Temperature!.Value).ToArray(),
    counted.Select(x => mamayevDensityFunc(x.Temperature!.Value, salinityProfile[2])).ToArray(),
    Colors.Red,
    $"Плотность при S = {salinityProfile[2]} (15м)")
    .AddAxisText(
    "Температура",
    "Плотность",
    "График 3. Формула Мамаева.")
    .SaveAndOpen("boussinesq_density.png");

Console.WriteLine("End");