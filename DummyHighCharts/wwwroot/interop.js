window.highchartsHelper = {
    renderChart: function (containerId, options) {
        if (typeof Highcharts === "undefined") {
            console.log("Highcharts is missing");
            return;
        }
        Highcharts.chart(containerId, options);
    },
    updateSeries: function (containerId, seriesIndex, data) {
        var chart = Highcharts.charts.find(c => c && c.renderTo.id === containerId);
        if (chart) {
            chart.series[seriesIndex].setData(data);
        }
    }
};
