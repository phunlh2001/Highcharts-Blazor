using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DummyHighCharts.Components.Pages;
public partial class LineChart
{
    private double newPointValue = 15;
    private List<double> dataPoints = new() { 7, 12, 16, 12, 18 };

    [Inject] IJSRuntime JsRuntime { get; set; } = null!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await RenderChart();
    }

    private async Task AddPoint()
    {
        dataPoints.Add(newPointValue);
        await JsRuntime.InvokeVoidAsync("highchartsHelper.updateSeries", "lineChartContainer", 0, dataPoints);
    }

    private async Task RenderChart()
    {
        var options = new
        {
            title = new { text = "Dynamic Line Chart" },
            series = new[]
            {
                new
                {
                    type = "line",
                    name = "Growth",
                    data = dataPoints
                }
            }
        };

        await JsRuntime.InvokeVoidAsync("highchartsHelper.renderChart", "lineChartContainer", options);
    }
}