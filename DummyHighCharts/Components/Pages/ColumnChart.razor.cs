using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DummyHighCharts.Components.Pages;
public partial class ColumnChart
{
    private double appleValue = 10;
    private double orangeValue = 5;
    private double pearValue = 3;
    private double bananaValue = 5;
    private double plumValue = 2;

    [Inject] IJSRuntime JsRuntime { get; set; } = null!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await RenderChart();
    }

    private async Task UpdateChart()
    {
        var data = new[]
        {
            appleValue, orangeValue, pearValue, bananaValue, plumValue
        };
        await JsRuntime.InvokeVoidAsync("highchartsHelper.updateSeries", "columnChartContainer", 0, data);
    }

    private async Task RenderChart()
    {
        var defaultValue = new[] { appleValue, orangeValue, pearValue, bananaValue, plumValue };

        var options = new
        {
            title = new { text = "Interactive Column Chart" },
            xAxis = new { categories = new[] { "Apples", "Oranges", "Pears", "Bananas", "Plums" } },
            series = new[]
            {
                new
                {
                    type = "column",
                    name = "Vitamins",
                    data = defaultValue
                }
            }
        };

        await JsRuntime.InvokeVoidAsync("highchartsHelper.renderChart", "columnChartContainer", options);
    }
}