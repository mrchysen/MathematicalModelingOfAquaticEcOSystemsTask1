namespace Code;

public class Interpolator
{
    public static List<Data> InterpolateData(
        List<Data> measuredData,
        Func<float, float, Data> dataCreator, // говорит как создать Data (с температурой или солёностью)
        Func<Data, float> dataAccessor, // говорит что получить (солёность или температуру)
        float step = 0.5f,
        float maxDepth = 20,
        float minDepth = 0)
    {
        measuredData = measuredData.OrderBy(d => d.Depth).ToList();

        var result = new List<Data>();

        for (float depth = minDepth; depth <= maxDepth; depth += step)
        {
            float data = LinearInterpolate(measuredData, depth, dataAccessor);
            result.Add(dataCreator(depth, data));
        }

        return result;
    }

    private static float LinearInterpolate(List<Data> data, float targetDepth, Func<Data, float> dataAccessor)
    {
        // Если глубина меньше минимальной - берем первое значение
        if (targetDepth <= data[0].Depth)
            return dataAccessor(data[0]);

        // Если глубина больше максимальной - берем последнее значение
        if (targetDepth >= data.Last().Depth)
            return dataAccessor(data.Last());

        // Находим два ближайших измерения
        for (int i = 0; i < data.Count - 1; i++)
        {
            if (targetDepth >= data[i].Depth && targetDepth <= data[i + 1].Depth)
            {
                float x1 = data[i].Depth;
                float x2 = data[i + 1].Depth;
                float y1 = dataAccessor(data[i]);
                float y2 = dataAccessor(data[i + 1]);

                return y1 + (y2 - y1) * (targetDepth - x1) / (x2 - x1);
            }
        }

        return dataAccessor(data.Last());
    }
}
