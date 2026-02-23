using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DummyHighCharts.Components.Pages;
public partial class PieChart
{
    private double waterValue = 61.41;
    private double fatValue = 11.84;
    private double carbValue = 4.67;
    private double proteinValue = 4.67;
    private double ashValue = 4.67;

    [Inject] IJSRuntime JsRuntime { get; set; } = null!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await RenderChart();
    }

    private async Task UpdateChart()
    {
        var data = new object[]
        {
            new { name = "Water", y = waterValue },
            new { name = "Fat", y = fatValue },
            new { name = "Carbohydrates", y = carbValue },
            new { name = "Protein", y = proteinValue },
            new { name = "Ash", y = ashValue }
        };
        await JsRuntime.InvokeVoidAsync("highchartsHelper.updateSeries", "pieChartContainer", 0, data);
    }

    private async Task RenderChart()
    {
        var options = new
        {
            chart = new
            {
                type = "pie",
                zooming = new
                {
                    type = "xy"
                },
                panning = new
                {
                    enabled = true,
                    type = "xy"
                },
                panKey = "shift"
            },
            title = new
            {
                text = "Egg Yolk Composition"
            },
            tooltip = new
            {
                valueSuffix = "%"
            },
            plotOptions = new
            {
                pie = new
                {
                    allowPointSelect = true,
                    cursor = "pointer",
                    dataLabels = new object[]
                    {
                        new
                        {
                            enabled = true,
                            distance = 20
                        },
                        new
                        {
                            enabled = true,
                            distance = -40,
                            format = "{point.percentage:.1f}%",
                            style = new
                            {
                                fontSize = "1.2em",
                                textOutline = "none",
                                opacity = 0.7
                            },
                            filter = new
                            {
                                @operator = ">",
                                property = "percentage",
                                value = 10
                            }
                        }
                    }
                }
            },
            series = new object[]
            {
                new
                {
                    name = "Percentage",
                    colorByPoint = true,
                    data = new object[]
                    {
                        new { name = "Water", y = waterValue },
                        new { name = "Fat", y = fatValue, sliced = true, selected = true },
                        new { name = "Carbohydrates", y = carbValue },
                        new { name = "Protein", y = proteinValue },
                        new { name = "Ash", y = ashValue }
                    }
                }
            }
        };

        await JsRuntime.InvokeVoidAsync("highchartsHelper.renderChart", "pieChartContainer", options);

    }
}