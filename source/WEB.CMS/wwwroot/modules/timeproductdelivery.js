$(document).ready(function () {
    time_product_delivery.init();
    $(window).on("resize", function () {
        time_product_delivery.fitTableHeight();
        time_product_delivery.pinHeader();
    });
});
var time_product_delivery = {
    _lastFrom: null,
    _lastTo: null,
    init: function () {
        time_product_delivery.Seach();
    },
    buildModel: function (fromDate, toDate) {
        return {
            FromDate: fromDate,
            ToDate: toDate,
            LoadType: $("#loadType").val()
        };
    },
    applyRange: function (fromDate, toDate) {
        time_product_delivery._lastFrom = fromDate;
        time_product_delivery._lastTo = toDate;
        time_product_delivery.GetListTimeProductDelivery(time_product_delivery.buildModel(fromDate, toDate));
    },
    Seach: function () {
        var text = $("#date_time_Car").val();
        if (!text) {
            time_product_delivery.applyRange(null, null);
            return;
        }
        var parse_value = text.split(" ")[0].split("-");
        var datetime = parse_value[2] + "/" + parse_value[1] + "/" + parse_value[0];
        time_product_delivery.applyRange(datetime, datetime);
    },
    GetListTimeProductDelivery: function (model) {
        $.ajax({
            url: "/SummaryReport/GetlistTimeProductDelivery",
            type: "post",
            data: { SearchModel: model },
            success: function (result) {
                $("#Grid-ListTimeProductDelivery").html(result);
                time_product_delivery.afterRender();
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.log("Status: " + textStatus);
            }
        });
    },
    afterRender: function () {
        time_product_delivery.pinHeader();
        time_product_delivery.fitTableHeight();
    },
    pinHeader: function () {
        var table = document.querySelector(".tpd-table");
        if (!table) return;
        var row1 = table.querySelector("thead tr:first-child");
        if (!row1) return;
        table.style.setProperty("--tpd-head-row1", Math.ceil(row1.getBoundingClientRect().height) + "px");
    },
    fitTableHeight: function () {
        var wrap = document.querySelector(".tpd-table-wrap");
        if (!wrap) return;
        var top = wrap.getBoundingClientRect().top;
        var maxH = Math.max(220, Math.floor(window.innerHeight - top - 12));
        wrap.style.maxHeight = maxH + "px";
        wrap.style.height = "auto";
    },
    getDateRangeBySelect: function () {
        const value = document.getElementById("Time").value;
        const now = new Date();
        let fromDate, toDate;

        function startOfDay(date) {
            return new Date(date.getFullYear(), date.getMonth(), date.getDate(), 0, 0, 0).toLocaleDateString("en-GB");
        }
        function endOfDay(date) {
            return new Date(date.getFullYear(), date.getMonth(), date.getDate(), 23, 59, 59).toLocaleDateString("en-GB");
        }

        switch (value) {
            case "1":
                fromDate = startOfDay(now);
                toDate = endOfDay(now);
                break;
            case "2":
                const yesterday = new Date(now);
                yesterday.setDate(now.getDate() - 1);
                fromDate = startOfDay(yesterday);
                toDate = endOfDay(yesterday);
                break;
            case "3":
                const day = now.getDay() === 0 ? 7 : now.getDay();
                fromDate = startOfDay(new Date(now.getFullYear(), now.getMonth(), now.getDate() - (day - 1)));
                toDate = endOfDay(now);
                break;
            case "4":
                const lastWeek = new Date(now);
                const lastWeekDay = lastWeek.getDay() === 0 ? 7 : lastWeek.getDay();
                lastWeek.setDate(now.getDate() - lastWeekDay - 6);
                fromDate = startOfDay(lastWeek);
                const toLastWeek = new Date(lastWeek);
                toLastWeek.setDate(lastWeek.getDate() + 6);
                toDate = endOfDay(toLastWeek);
                break;
            case "5":
                fromDate = startOfDay(new Date(now.getFullYear(), now.getMonth(), 1));
                toDate = endOfDay(new Date(now.getFullYear(), now.getMonth() + 1, 0));
                break;
            case "6":
                const lastMonth = now.getMonth() - 1;
                const year = lastMonth < 0 ? now.getFullYear() - 1 : now.getFullYear();
                const month = (lastMonth + 12) % 12;
                fromDate = startOfDay(new Date(year, month, 1));
                toDate = endOfDay(new Date(year, month + 1, 0));
                break;
            default:
                fromDate = null;
                toDate = null;
        }
        time_product_delivery.applyRange(fromDate, toDate);
    },
    Export: function () {
        var model = time_product_delivery.buildModel(time_product_delivery._lastFrom, time_product_delivery._lastTo);
        $("#btnExport").prop("disabled", true);
        _global_function.AddLoading();
        $.ajax({
            url: "/SummaryReport/ExportTimeProductDelivery",
            type: "Post",
            data: { SearchModel: model },
            success: function (result) {
                _global_function.RemoveLoading();
                $("#btnExport").prop("disabled", false);
                if (result.isSuccess) {
                    _msgalert.success(result.message);
                    window.location.href = result.path;
                } else {
                    _msgalert.error(result.message);
                }
            },
            error: function () {
                _global_function.RemoveLoading();
                $("#btnExport").prop("disabled", false);
            }
        });
    }
};
