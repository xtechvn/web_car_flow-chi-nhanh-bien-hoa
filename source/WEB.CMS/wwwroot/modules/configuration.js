$(document).ready(function () {
    function openEdit(viewId, editId) {
        $(viewId).addClass('is-hidden');
        $(editId).addClass('is-open');
    }
    function closeEdit(viewId, editId) {
        $(editId).removeClass('is-open');
        $(viewId).removeClass('is-hidden');
    }

    $('.edit-time').on('click', function () {
        openEdit('#cutoff_view', '#cutoff_edit');
    });
    $('.cfg-cancel-time').on('click', function () {
        closeEdit('#cutoff_view', '#cutoff_edit');
    });
    $('.check-time').on('click', function () {
        _configuration.LuuTime();
    });

    $('.edit-ratio').on('click', function () {
        openEdit('#ratio_view', '#ratio_edit');
    });
    $('.cfg-cancel-ratio').on('click', function () {
        closeEdit('#ratio_view', '#ratio_edit');
    });
    $('.check-ratio').on('click', function () {
        _configuration.LuuWeightRatio();
    });

    $('.edit-date-format').on('click', function () {
        openEdit('#date_view', '#date_edit');
    });
    $('.cfg-cancel-date-format').on('click', function () {
        closeEdit('#date_view', '#date_edit');
    });
    $('.check-date-format').on('click', function () {
        _configuration.LuuDateFormat();
    });

    $(document).on('click', '.btn-upload-trough', function () {
        var code = parseInt($(this).data('code'), 10);
        _configuration.UploadTroughAudio(code, this);
    });
});

var _configuration = {
    LuuTime: function () {
        var time = $('#ExpireDate').val();
        var Id = $('#Id').val();
        $.ajax({
            url: '/Configuration/Setup',
            type: 'post',
            data: { time: time, id: Id },
            success: function (result) {
                if (result.status == 0) {
                    _msgalert.success(result.msg);
                    setTimeout(function () { location.reload(); }, 800);
                } else {
                    _msgalert.error(result.msg);
                }
            },
            error: function () {
                _msgalert.error('Cập nhật thất bại');
            }
        });
    },
    LuuWeightRatio: function () {
        var ratio = $('#WeightRatioValue').val();
        var id = $('#WeightRatioId').val();
        $.ajax({
            url: '/Configuration/SetupWeightRatio',
            type: 'post',
            data: { id: id, ratio: ratio },
            success: function (result) {
                if (result.status == 0) {
                    _msgalert.success(result.msg);
                    setTimeout(function () { location.reload(); }, 800);
                } else {
                    _msgalert.error(result.msg);
                }
            },
            error: function () {
                _msgalert.error('Cập nhật thất bại');
            }
        });
    },
    LuuDateFormat: function () {
        var format = $('input[name="DateFormatOption"]:checked').val() || 'dd/MM/yyyy';
        var id = $('#DateFormatId').val();
        $.ajax({
            url: '/Configuration/SetupDateFormat',
            type: 'post',
            data: { id: id, format: format },
            success: function (result) {
                if (result.status == 0) {
                    _msgalert.success(result.msg);
                    setTimeout(function () { location.reload(); }, 800);
                } else {
                    _msgalert.error(result.msg);
                }
            },
            error: function () {
                _msgalert.error('Cập nhật thất bại');
            }
        });
    },
    UploadTroughAudio: function (codeValue, btn) {
        var $btn = $(btn);
        var $status = $('[data-trough-status="' + codeValue + '"]');
        var input = document.querySelector('input[data-trough-file="' + codeValue + '"]');
        if (!input || !input.files || !input.files.length) {
            _msgalert.error('Chọn file audio trước khi upload.');
            return;
        }
        var file = input.files[0];
        var form = new FormData();
        form.append('codeValue', codeValue);
        form.append('file', file);

        $btn.prop('disabled', true);
        $status.removeClass('is-ok is-err').text('Đang upload…');

        $.ajax({
            url: '/Configuration/UploadTroughAudio',
            type: 'post',
            data: form,
            processData: false,
            contentType: false,
            success: function (result) {
                $btn.prop('disabled', false);
                if (result.status == 0) {
                    $status.addClass('is-ok').text(result.msg || 'OK');
                    _msgalert.success(result.msg);
                    var $audio = $('audio[data-audio-for="' + codeValue + '"]');
                    if ($audio.length && result.url) {
                        $audio.attr('src', result.url);
                        try { $audio[0].load(); } catch (e) { }
                    } else if (result.url) {
                        setTimeout(function () { location.reload(); }, 600);
                    }
                    if (input) input.value = '';
                } else {
                    $status.addClass('is-err').text(result.msg || 'Thất bại');
                    _msgalert.error(result.msg || 'Upload thất bại');
                }
            },
            error: function () {
                $btn.prop('disabled', false);
                $status.addClass('is-err').text('Lỗi kết nối');
                _msgalert.error('Upload thất bại');
            }
        });
    }
};
