(function () {
    var state = { pageIndex: 1, pageSize: 50, totalPages: 1 };

    function pad(n) { return n < 10 ? "0" + n : "" + n; }
    function tickClock() {
        var d = new Date();
        var days = ["Chủ Nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy"];
        $("#worDay").text(days[d.getDay()] + ", " + pad(d.getDate()) + "/" + pad(d.getMonth() + 1) + "/" + d.getFullYear());
        $("#worTime").text(pad(d.getHours()) + ":" + pad(d.getMinutes()) + ":" + pad(d.getSeconds()));
    }

    function kg(v) {
        if (v === null || v === undefined || v === "") return "";
        var n = Math.round(Number(v));
        if (isNaN(n)) return "";
        return n.toLocaleString("en-US");
    }

    function dash(v) { return v ? v : "-"; }

    function syncDateRange() {
        var from = $("#worFrom").val();
        var to = $("#worTo").val();
        if (from && to && from > to) $("#worTo").val(from);
    }

    function syncPlateClear() {
        var hasText = $.trim($("#worPlate").val() || "") !== "";
        $("#worPlateClear").prop("hidden", !hasText);
        $("#worPlate").toggleClass("has-clear", hasText);
    }

    function searchModel() {
        syncDateRange();
        return {
            FromDate: $("#worFrom").val(),
            ToDate: $("#worTo").val(),
            VehicleNumber: $.trim($("#worPlate").val() || ""),
            PageIndex: state.pageIndex,
            PageSize: state.pageSize
        };
    }

    function approveHtml(text) {
        if (!text) return "-";
        var cls = text === "OK" ? "wor-ok" : "wor-bad";
        return '<span class="' + cls + '">' + text + "</span>";
    }

    function tareHtml(v) {
        if (v === null || v === undefined || v === "") return "-";
        var n = Number(v);
        var txt = kg(n);
        if (n < 0) return '<span class="neg">(' + kg(Math.abs(n)) + ")</span>";
        return txt;
    }

    function renderHead(maxObd) {
        var obdTh = "";
        for (var i = 1; i <= maxObd; i++) obdTh += '<th class="g-obd">OBD' + i + "</th>";
        $("#worHead").html(
            "<tr>" +
            '<th class="g-info" rowspan="2">STT</th>' +
            '<th class="g-info" colspan="3">Thông tin xe</th>' +
            '<th class="g-obd" colspan="' + maxObd + '">OBD lấy chung xe</th>' +
            '<th class="g-time" colspan="5">Thời gian (hh:mm)</th>' +
            '<th class="g-check" colspan="2">Kiểm tra cân</th>' +
            '<th class="g-weight" colspan="4">Khối lượng (kg)</th>' +
            "</tr><tr>" +
            '<th class="g-info">Ngày đăng tải</th><th class="g-info">Biển số xe</th><th class="g-info">Tên đại lý</th>' +
            obdTh +
            '<th class="g-time">Giờ đăng tải</th><th class="g-time">Giờ cân vào</th><th class="g-time">Giờ cân ra</th><th class="g-time">Vào máng</th><th class="g-time">Ra máng</th>' +
            '<th class="g-check">CL cho phép</th><th class="g-check">Duyệt cân xe</th>' +
            '<th class="g-weight">TL trên PXH</th><th class="g-weight">Net cân vào</th><th class="g-weight">Net cân ra</th><th class="g-weight">Chênh lệch bì</th>' +
            "</tr>"
        );
    }

    function renderRows(rows, maxObd) {
        if (!rows || !rows.length) {
            $("#worBody").html('<tr><td class="wor-empty" colspan="' + (14 + maxObd) + '">Không có dữ liệu</td></tr>');
            return;
        }
        var html = "";
        rows.forEach(function (r) {
            html += "<tr>";
            html += "<td>" + r.stt + "</td>";
            html += "<td>" + dash(r.registerDayMonth) + "</td>";
            html += '<td class="plate">' + dash(r.vehicleNumber) + "</td>";
            html += '<td class="left">' + dash(r.dealerName) + "</td>";
            var obds = r.obdDeliveries || [];
            for (var i = 0; i < maxObd; i++) html += "<td>" + (obds[i] || "-") + "</td>";
            html += "<td>" + dash(r.registerTime) + "</td>";
            html += "<td>" + dash(r.weighInTime) + "</td>";
            html += "<td>" + dash(r.weighOutTime) + "</td>";
            html += "<td>" + dash(r.intoTroughTime) + "</td>";
            html += "<td>" + dash(r.outTroughTime) + "</td>";
            html += "<td>" + (r.allowedDiffKg != null ? kg(r.allowedDiffKg) : "-") + "</td>";
            html += "<td>" + approveHtml(r.weightApproveStatus) + "</td>";
            html += "<td>" + (r.pxhNetWeightKg != null ? kg(r.pxhNetWeightKg) : "-") + "</td>";
            html += "<td>" + (r.netWeightInKg != null ? kg(r.netWeightInKg) : "-") + "</td>";
            html += "<td>" + (r.netWeightOutKg != null ? kg(r.netWeightOutKg) : "-") + "</td>";
            html += "<td>" + tareHtml(r.tareDiffKg) + "</td>";
            html += "</tr>";
        });
        $("#worBody").html(html);
    }

    function load() {
        $("#worBody").html('<tr><td class="wor-empty">Đang tải...</td></tr>');
        $.ajax({
            url: "/SummaryReport/GetWeighOutDailyReport",
            type: "POST",
            data: searchModel()
        }).done(function (rs) {
            if (!rs || !rs.isSuccess || !rs.data) {
                $("#worBody").html('<tr><td class="wor-empty">Không tải được báo cáo</td></tr>');
                return;
            }
            var d = rs.data;
            state.pageIndex = d.pageIndex || 1;
            state.totalPages = d.totalPages || 1;
            var kpi = d.kpi || {};
            $("#kpiReg").text(kg(kpi.totalRegistered || 0));
            $("#kpiDone").text(kg(kpi.totalCompleted || 0));
            $("#kpiObd").text(kg(kpi.totalObd || 0));
            $("#kpiNet").text(kg(kpi.totalNetWeightKg || 0));
            var maxObd = d.maxObdCount || 1;
            renderHead(maxObd);
            renderRows(d.rows || [], maxObd);
            pinTable();
            $("#worPageInfo").text("Trang " + state.pageIndex + "/" + state.totalPages + " · " + (d.totalRows || 0) + " xe");
        }).fail(function () {
            $("#worBody").html('<tr><td class="wor-empty">Không tải được báo cáo</td></tr>');
        });
    }

    $(function () {
        tickClock();
        setInterval(tickClock, 1000);
        $("#worFrom, #worTo").on("change", function () {
            syncDateRange();
            state.pageIndex = 1;
            load();
        });
        $("#worSearch").on("click", function () {
            state.pageIndex = 1;
            load();
        });
        $("#worPlate").on("input", syncPlateClear);
        $("#worPlate").on("keydown", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                state.pageIndex = 1;
                load();
            }
        });
        $("#worPlateClear").on("click", function () {
            $("#worPlate").val("");
            syncPlateClear();
            state.pageIndex = 1;
            load();
            $("#worPlate").focus();
        });
        syncPlateClear();
        $("#worPageSize").on("change", function () {
            state.pageSize = parseInt($(this).val(), 10) || 50;
            state.pageIndex = 1;
            load();
        });
        $("#worPrev").on("click", function () {
            if (state.pageIndex > 1) { state.pageIndex--; load(); }
        });
        $("#worNext").on("click", function () {
            if (state.pageIndex < state.totalPages) { state.pageIndex++; load(); }
        });
        $("#worExport").on("click", function () {
            $.ajax({
                url: "/SummaryReport/ExportWeighOutDailyReport",
                type: "POST",
                data: searchModel()
            }).done(function (rs) {
                if (rs && rs.isSuccess && rs.path) window.location.href = rs.path;
                else alert((rs && rs.message) || "Xuất Excel thất bại");
            }).fail(function () { alert("Xuất Excel thất bại"); });
        });
        $(window).on("resize", pinTable);
        load();
    });

    function pinCell(cell, left, last) {
        if (!cell) return;
        cell.classList.add("wor-pin");
        if (last) cell.classList.add("wor-pin-last");
        cell.style.left = left + "px";
    }

    function pinTable() {
        var table = document.getElementById("worTable");
        if (!table) return;
        var headRows = table.querySelectorAll("thead tr");
        if (headRows.length < 2) return;

        var row1Height = Math.ceil(headRows[0].getBoundingClientRect().height);
        table.style.setProperty("--wor-head-row1", row1Height + "px");

        var widths = [0, 0, 0, 0];
        var sample = table.querySelector("tbody tr");
        if (sample && sample.children.length >= 4 && !sample.querySelector(".wor-empty")) {
            for (var i = 0; i < 4; i++) widths[i] = Math.ceil(sample.children[i].getBoundingClientRect().width);
        } else {
            widths[0] = Math.ceil(headRows[0].children[0].getBoundingClientRect().width);
            for (var h = 0; h < 3; h++) widths[h + 1] = Math.ceil(headRows[1].children[h].getBoundingClientRect().width);
        }

        var lefts = [0, widths[0], widths[0] + widths[1], widths[0] + widths[1] + widths[2]];
        pinCell(headRows[0].children[0], lefts[0], false);
        pinCell(headRows[0].children[1], lefts[1], true);
        pinCell(headRows[1].children[0], lefts[1], false);
        pinCell(headRows[1].children[1], lefts[2], false);
        pinCell(headRows[1].children[2], lefts[3], true);

        table.querySelectorAll("tbody tr").forEach(function (tr) {
            if (tr.querySelector(".wor-empty") || tr.children.length < 4) return;
            for (var c = 0; c < 4; c++) pinCell(tr.children[c], lefts[c], c === 3);
        });
    }
})();
