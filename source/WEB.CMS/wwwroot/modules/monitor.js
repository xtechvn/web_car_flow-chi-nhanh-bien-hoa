var _monitor = {
    page: 1,
    pageSize: 20,
    totalPages: 1,
    from: null,
    to: null,
    /** Phân trang trong lightbox */
    detailPlate: null,
    detailPage: 1,
    detailPageSize: 10,

    init: function () {
        this.initDateRange();
        this.setToday();

        $('#mon_btn_search').on('click', function () { _monitor.page = 1; _monitor.searchList(); });
        $('#mon_btn_today').on('click', function () {
            _monitor.setToday();
            _monitor.page = 1;
            _monitor.searchList();
        });
        $('#mon_btn_week').on('click', function () {
            _monitor.setWeek();
            _monitor.page = 1;
            _monitor.searchList();
        });
        $('#mon_plate').on('keydown', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                _monitor.page = 1;
                _monitor.searchList();
            }
        });

        $(document).on('click', '.mon-link-more', function (e) {
            e.stopPropagation();
            $(this).closest('.mon-tl-item').toggleClass('open');
        });

        // Phân trang danh sách xe
        $(document).on('click', '#mon_vehicles_pager .mon-page-btn', function () {
            var p = parseInt($(this).data('page'), 10);
            if (!isNaN(p)) { _monitor.page = p; _monitor.searchList(); }
        });

        // Phân trang lightbox
        $(document).on('click', '#mon_pager .mon-page-btn', function () {
            var p = parseInt($(this).data('page'), 10);
            if (!isNaN(p) && _monitor.detailPlate) {
                _monitor.openDetail(_monitor.detailPlate, p);
            }
        });

        $(document).on('click', '.mon-plate-link', function (e) {
            e.preventDefault();
            e.stopPropagation();
            var plate = $(this).data('plate') || $(this).text();
            _monitor.openDetail(plate, 1);
        });

        $(document).on('click', '#mon_vehicles_body tr', function (e) {
            if ($(e.target).closest('button, a').length) return;
            var plate = $(this).find('.mon-plate-link').data('plate')
                || $(this).find('.mon-plate-link').text();
            if (plate) _monitor.openDetail(plate, 1);
        });

        $('#mon_lb_close, #mon_lb_backdrop').on('click', function () { _monitor.closeLightbox(); });
        $(document).on('keydown.monLb', function (e) {
            if (e.key === 'Escape' && $('#mon_lightbox').hasClass('is-open')) {
                _monitor.closeLightbox();
            }
        });
    },

    initDateRange: function () {
        var $el = $('#mon_daterange');
        if (!$el.length || typeof $el.daterangepicker !== 'function' || typeof moment === 'undefined') {
            console.warn('Monitor: daterangepicker/moment chưa sẵn sàng');
            var t = new Date();
            this.from = this.fmtIso(t);
            this.to = this.fmtIso(t);
            return;
        }

        var start = moment().startOf('day');
        var end = moment().endOf('day');
        this.from = start.format('YYYY-MM-DD');
        this.to = end.format('YYYY-MM-DD');

        $el.daterangepicker({
            startDate: start,
            endDate: end,
            autoApply: true,
            opens: 'left',
            maxSpan: { days: 31 },
            locale: {
                format: 'DD/MM/YYYY',
                separator: ' - ',
                applyLabel: 'Chọn',
                cancelLabel: 'Hủy',
                fromLabel: 'Từ',
                toLabel: 'Đến',
                customRangeLabel: 'Tùy chọn',
                daysOfWeek: ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7'],
                monthNames: ['Tháng 1', 'Tháng 2', 'Tháng 3', 'Tháng 4', 'Tháng 5', 'Tháng 6',
                    'Tháng 7', 'Tháng 8', 'Tháng 9', 'Tháng 10', 'Tháng 11', 'Tháng 12'],
                firstDay: 1
            },
            ranges: {
                'Hôm nay': [moment(), moment()],
                '7 ngày gần nhất': [moment().subtract(6, 'days'), moment()],
                '30 ngày gần nhất': [moment().subtract(29, 'days'), moment()]
            }
        }, function (start, end) {
            _monitor.from = start.format('YYYY-MM-DD');
            _monitor.to = end.format('YYYY-MM-DD');
        });

        $el.on('apply.daterangepicker', function (ev, picker) {
            _monitor.from = picker.startDate.format('YYYY-MM-DD');
            _monitor.to = picker.endDate.format('YYYY-MM-DD');
        });
    },

    setToday: function () {
        var start = moment().startOf('day');
        var end = moment().endOf('day');
        this.from = start.format('YYYY-MM-DD');
        this.to = end.format('YYYY-MM-DD');
        var $el = $('#mon_daterange');
        if ($el.data('daterangepicker')) {
            $el.data('daterangepicker').setStartDate(start);
            $el.data('daterangepicker').setEndDate(end);
        }
        $el.val(start.format('DD/MM/YYYY') + ' - ' + end.format('DD/MM/YYYY'));
    },

    setWeek: function () {
        var start = moment().subtract(6, 'days').startOf('day');
        var end = moment().endOf('day');
        this.from = start.format('YYYY-MM-DD');
        this.to = end.format('YYYY-MM-DD');
        var $el = $('#mon_daterange');
        if ($el.data('daterangepicker')) {
            $el.data('daterangepicker').setStartDate(start);
            $el.data('daterangepicker').setEndDate(end);
        }
        $el.val(start.format('DD/MM/YYYY') + ' - ' + end.format('DD/MM/YYYY'));
    },

    fmtIso: function (d) {
        var y = d.getFullYear();
        var m = String(d.getMonth() + 1).padStart(2, '0');
        var day = String(d.getDate()).padStart(2, '0');
        return y + '-' + m + '-' + day;
    },

    fmtDateTime: function (v) {
        if (!v) return '—';
        var d = new Date(v);
        if (isNaN(d.getTime())) return v;
        var dd = String(d.getDate()).padStart(2, '0');
        var mm = String(d.getMonth() + 1).padStart(2, '0');
        var yy = d.getFullYear();
        var hh = String(d.getHours()).padStart(2, '0');
        var mi = String(d.getMinutes()).padStart(2, '0');
        return dd + '/' + mm + '/' + yy + ' lúc ' + hh + ':' + mi;
    },

    esc: function (s) {
        return String(s == null ? '' : s)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    },

    /** Tìm listing theo khoảng ngày + biển xấp xỉ (không mở lightbox). */
    searchList: function () {
        if (!this.from || !this.to) {
            if (window._msgalert) _msgalert.error('Vui lòng chọn khoảng ngày');
            else alert('Vui lòng chọn khoảng ngày');
            return;
        }

        this.closeLightbox();

        var plateFilter = ($('#mon_plate').val() || '').trim();

        $('#mon_empty').text('Đang tải...').show();
        $('#mon_vehicles_body').empty();
        $('#mon_vehicles_pager').hide();

        $.ajax({
            url: '/Monitor/Search',
            type: 'GET',
            dataType: 'json',
            data: {
                plate: plateFilter,
                from: this.from,
                to: this.to,
                category: $('#mon_category').val(),
                detail: false,
                page: this.page,
                pageSize: this.pageSize
            },
            success: function (res) {
                if (!res || res.status !== 0 || !res.data) {
                    $('#mon_empty').text((res && res.msg) ? res.msg : 'Không tải được dữ liệu').show();
                    return;
                }
                _monitor.renderVehicles(res.data);
            },
            error: function (xhr) {
                var msg = 'Lỗi kết nối. Thử lại sau.';
                if (xhr && xhr.responseJSON && xhr.responseJSON.msg) msg = xhr.responseJSON.msg;
                $('#mon_empty').text(msg).show();
            }
        });
    },

    renderVehicles: function (data) {
        var vehicles = data.vehicles || [];
        this.totalPages = data.totalPages || 1;
        this.page = data.page || 1;

        if (!vehicles.length) {
            $('#mon_vehicles_body').empty();
            $('#mon_vehicles_pager').hide();
            var q = ($('#mon_plate').val() || '').trim();
            $('#mon_empty').text(q
                ? ('Không có biển nào khớp “' + q + '” trong khoảng ngày này.')
                : 'Không có xe nào trong khoảng ngày này. Thử mở rộng ngày hoặc bỏ lọc loại việc.').show();
            return;
        }

        $('#mon_empty').hide();
        var rows = vehicles.map(function (v) {
            var plate = v.plate || v.plateNormalized || '—';
            var last = _monitor.fmtDateTime(v.lastOccurredAt);
            var reg = v.registeredAt ? _monitor.fmtDateTime(v.registeredAt) : '—';
            var who = '';
            if (v.lastWhoVi) who += v.lastWhoVi;
            if (v.lastTitleVi) who += (who ? ' · ' : '') + v.lastTitleVi;
            return '<tr data-plate="' + _monitor.esc(plate) + '">'
                + '<td><button type="button" class="mon-plate-link" data-plate="' + _monitor.esc(plate) + '">' + _monitor.esc(plate) + '</button></td>'
                + '<td>' + _monitor.esc(last) + '</td>'
                + '<td>' + _monitor.esc(reg) + '</td>'
                + '<td>' + (v.queueNumber != null ? _monitor.esc(v.queueNumber) : '—') + '</td>'
                + '<td>' + _monitor.esc(v.eventCount != null ? v.eventCount : 0) + '</td>'
                + '<td><span class="muted">' + _monitor.esc(who || '—') + '</span></td>'
                + '</tr>';
        }).join('');

        $('#mon_vehicles_body').html(rows);
        this.renderListPager(data);
    },

    renderListPager: function (data) {
        var total = data.total || 0;
        var pages = data.totalPages || 1;
        var page = data.page || 1;
        if (total <= 0) { $('#mon_vehicles_pager').hide(); return; }

        var btns = '';
        btns += '<button type="button" class="mon-page-btn" data-page="' + (page - 1) + '" ' + (page <= 1 ? 'disabled' : '') + '>‹</button>';
        var start = Math.max(1, page - 2);
        var end = Math.min(pages, start + 4);
        for (var i = start; i <= end; i++) {
            btns += '<button type="button" class="mon-page-btn' + (i === page ? ' active' : '') + '" data-page="' + i + '">' + i + '</button>';
        }
        btns += '<button type="button" class="mon-page-btn" data-page="' + (page + 1) + '" ' + (page >= pages ? 'disabled' : '') + '>›</button>';

        $('#mon_vehicles_pager').html(
            '<div>Trang ' + page + ' / ' + pages + ' · tổng ' + total + ' xe</div>'
            + '<div style="display:flex;gap:6px;">' + btns + '</div>'
        ).show();
    },

    openDetail: function (plate, page) {
        plate = (plate || '').trim();
        if (!plate) return;
        if (!this.from || !this.to) {
            if (window._msgalert) _msgalert.error('Vui lòng chọn khoảng ngày');
            else alert('Vui lòng chọn khoảng ngày');
            return;
        }

        this.detailPlate = plate;
        this.detailPage = page || 1;

        $('#mon_lightbox').addClass('is-open').attr('aria-hidden', 'false');
        $('body').css('overflow', 'hidden');
        $('#mon_lb_title').text('Nhật ký xe · ' + plate);
        $('#mon_lb_loading').show().text('Đang tải...');
        $('#mon_lb_content').addClass('mon-summary-hidden');
        $('#mon_timeline').empty();
        $('#mon_pager').hide();
        $('#mon_lb_empty').hide();

        $.ajax({
            url: '/Monitor/Search',
            type: 'GET',
            dataType: 'json',
            data: {
                plate: plate,
                from: this.from,
                to: this.to,
                category: $('#mon_category').val(),
                detail: true,
                page: this.detailPage,
                pageSize: this.detailPageSize
            },
            success: function (res) {
                $('#mon_lb_loading').hide();
                if (!res || res.status !== 0 || !res.data) {
                    $('#mon_lb_content').removeClass('mon-summary-hidden');
                    $('#mon_lb_empty').text((res && res.msg) ? res.msg : 'Không tải được dữ liệu').show();
                    return;
                }
                _monitor.renderDetail(res.data);
            },
            error: function () {
                $('#mon_lb_loading').hide();
                $('#mon_lb_content').removeClass('mon-summary-hidden');
                $('#mon_lb_empty').text('Lỗi kết nối. Thử lại sau.').show();
            }
        });
    },

    closeLightbox: function () {
        $('#mon_lightbox').removeClass('is-open').attr('aria-hidden', 'true');
        $('body').css('overflow', '');
        this.detailPlate = null;
        this.detailPage = 1;
    },

    renderDetail: function (data) {
        $('#mon_lb_content').removeClass('mon-summary-hidden');
        $('#mon_sum_plate').text(data.plate || data.plateNormalized || this.detailPlate || '—');
        $('#mon_sum_reg').text(data.registeredAt ? this.fmtDateTime(data.registeredAt) : 'Chưa rõ trong khoảng lọc');
        $('#mon_sum_queue').text(data.queueNumber != null ? data.queueNumber : '—');
        var last = '';
        if (data.lastWhoVi) last += data.lastWhoVi;
        if (data.lastTitleVi) last += (last ? ' · ' : '') + data.lastTitleVi;
        if (data.lastOccurredAt) last += (last ? ' · ' : '') + this.fmtDateTime(data.lastOccurredAt);
        $('#mon_sum_last').text(last || '—');

        $('#mon_audio_scale').toggleClass('ok', !!data.scaleOk).toggleClass('bad', data.scaleOk === false);
        $('#mon_audio_trough').toggleClass('ok', !!data.troughOk).toggleClass('bad', data.troughOk === false);
        $('#mon_audio_scale_txt').text(data.scaleAudioSummaryVi || '—');
        $('#mon_audio_trough_txt').text(data.troughAudioSummaryVi || '—');

        var items = data.items || [];
        if (!items.length) {
            $('#mon_timeline').empty();
            $('#mon_pager').hide();
            $('#mon_lb_empty').text('Không có sự kiện nào trong khoảng thời gian này.').show();
            return;
        }

        $('#mon_lb_empty').hide();
        $('#mon_timeline').html(items.map(function (e) { return _monitor.renderItem(e); }).join(''));
        this.renderDetailPager(data);
    },

    renderItem: function (e) {
        var tone = this.esc(e.tone || '');
        var time = this.fmtDateTime(e.occurredAt);
        var title = this.esc(e.titleVi || e.action || 'Sự kiện');
        var body = e.bodyVi || '';
        var who = this.esc(e.whoVi || '');

        var facts = '';
        facts += this.fact('Việc gì đã xảy ra', e.whatVi || title);
        facts += this.fact('Ai làm', e.whoVi || '—');
        facts += this.fact('Làm ở đâu', e.whereVi || '—');
        facts += this.fact('Nút bấm', e.buttonVi || 'Không — hệ thống tự chạy');

        if (e.changeLabelVi && (e.changeFrom || e.changeTo)) {
            facts += '<div class="mon-fact"><div class="lab">' + this.esc(e.changeLabelVi) + ' — trước và sau</div>'
                + '<div class="mon-change"><span class="mon-box old">' + this.esc(e.changeFrom || '—') + '</span>'
                + '<span>→</span><span class="mon-box new">' + this.esc(e.changeTo || '—') + '</span></div></div>';
        }

        var audioLis = '';
        (e.audioFactsVi || []).forEach(function (a) {
            audioLis += '<li><span>' + (a.ok ? '✅' : '⚠️') + '</span><span>' + _monitor.esc(a.text) + '</span></li>';
        });
        if (audioLis) {
            facts += '<div class="mon-fact full"><div class="lab">Loa gọi cân &amp; loa gọi máng</div>'
                + '<ul class="mon-checks">' + audioLis + '</ul></div>';
        }

        return '<li class="mon-tl-item ' + tone + '">'
            + '<span class="mon-tl-dot"></span>'
            + '<div class="mon-tl-time">' + this.esc(time) + '</div>'
            + '<div class="mon-tl-title">' + title + '</div>'
            + '<div class="mon-tl-body">' + body + '</div>'
            + (who ? '<div class="mon-tl-who">' + who + '</div>' : '')
            + '<div style="margin-top:6px"><button type="button" class="mon-link mon-link-more">Xem thêm</button></div>'
            + '<div class="mon-tl-detail"><div class="mon-facts">' + facts + '</div></div>'
            + '</li>';
    },

    fact: function (lab, val) {
        return '<div class="mon-fact"><div class="lab">' + this.esc(lab) + '</div><div><strong>'
            + this.esc(val) + '</strong></div></div>';
    },

    renderDetailPager: function (data) {
        var total = data.total || 0;
        var pages = data.totalPages || 1;
        var page = data.page || 1;
        if (total <= 0) { $('#mon_pager').hide(); return; }

        var btns = '';
        btns += '<button type="button" class="mon-page-btn" data-page="' + (page - 1) + '" ' + (page <= 1 ? 'disabled' : '') + '>‹</button>';
        var start = Math.max(1, page - 2);
        var end = Math.min(pages, start + 4);
        for (var i = start; i <= end; i++) {
            btns += '<button type="button" class="mon-page-btn' + (i === page ? ' active' : '') + '" data-page="' + i + '">' + i + '</button>';
        }
        btns += '<button type="button" class="mon-page-btn" data-page="' + (page + 1) + '" ' + (page >= pages ? 'disabled' : '') + '>›</button>';

        $('#mon_pager').html(
            '<div>Trang ' + page + ' / ' + pages + ' · tổng ' + total + ' việc</div>'
            + '<div style="display:flex;gap:6px;">' + btns + '</div>'
        ).show();
    }
};

$(function () { _monitor.init(); });
