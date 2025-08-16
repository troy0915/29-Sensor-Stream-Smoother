using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SensorStream
{
    private List<float> readings;
    private int windowSize;
    private float spikeThreshold;

    public SensorStream(IEnumerable<string> inputReadings, int windowSize, float spikeThreshold)
    {
        readings = ParseReadings(inputReadings);
        if (windowSize <= 0 || windowSize > readings.Count)
            throw new ArgumentException("Window size must be > 0 and <= number of readings.");

        this.windowSize = windowSize;
        this.spikeThreshold = spikeThreshold;
    }

    private List<float> ParseReadings(IEnumerable<string> inputs)
    {
        var parsed = new List<float>();
        foreach (var s in inputs)
        {
            if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                parsed.Add(value);
            else
                throw new FormatException($"Invalid numeric value: {s}");
        }
        return parsed;
    }

    public List<float> MovingAverage()
    {
        var result = new List<float>();

        for (int i = 0; i < readings.Count; i++)
        {
            int start = Math.Max(0, i - windowSize + 1);
            var window = readings.Skip(start).Take(i - start + 1);
            result.Add(window.Average());
        }

        return result;
    }

    public List<int> DetectSpikes()
    {
        var smoothed = MovingAverage();
        var spikeIndices = new List<int>();

        for (int i = 0; i < readings.Count; i++)
        {
            if (Math.Abs(readings[i] - smoothed[i]) > spikeThreshold)
                spikeIndices.Add(i);
        }

        return spikeIndices;
    }
}


namespace _29__Sensor_Stream_Smoother
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rawData = new List<string> { "10", "10.5", "11", "50", "11.2", "10.8", "10.9" };
            int window = 3;
            float threshold = 10.0f;

            try
            {
                var stream = new SensorStream(rawData, window, threshold);

                var smoothed = stream.MovingAverage();
                var spikes = stream.DetectSpikes();

                Console.WriteLine("Original readings: " + string.Join(", ", rawData));
                Console.WriteLine("Smoothed readings: " + string.Join(", ", smoothed.Select(x => x.ToString("F2"))));
                Console.WriteLine("Spike indices: " + string.Join(", ", spikes));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}




