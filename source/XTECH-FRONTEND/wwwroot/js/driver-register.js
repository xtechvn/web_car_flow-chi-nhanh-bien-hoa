(function () {
    const API_BASE_URL = "/api";
    const ENDPOINTS = {
        REGISTER: "/carregistration/registerV2",
        ACTIVE: "/carregistration/active-registration",
        SESSION: "/driver-profile/session",
        EXISTS: "/driver-profile/exists",
        LOGIN: "/driver-profile/login",
        SAVE: "/driver-profile/save",
        LOGOUT: "/driver-profile/logout"
    };

    let countdownTimer = null;
    let isSubmitting = false;
    let formLocked = false;
    let cutoffLocked = false;
    let plateLookupTimer = null;
    let plateLookupSeq = 0;
    let lockedPlate = "";

    const $ = (id) => document.getElementById(id);

    function showLoading(show) {
        const submitBtn = $("submitBtn");
        const statusMessage = $("statusMessage");
        if (show) {
            submitBtn.disabled = true;
            submitBtn.textContent = "Đang xử lý...";
            statusMessage.className = "status";
            statusMessage.textContent = "Đang gửi yêu cầu đăng ký...";
            isSubmitting = true;
        } else {
            isSubmitting = false;
            if (!formLocked && !cutoffLocked) {
                submitBtn.disabled = false;
                submitBtn.textContent = "GỬI ĐĂNG KÝ";
            }
        }
    }

    function showError(message) {
        $("statusMessage").className = "status err";
        $("statusMessage").textContent = message;
    }

    function showSuccess(message) {
        $("statusMessage").className = "status ok";
        $("statusMessage").textContent = message;
    }

    function formatSeconds(diff) {
        const mins = Math.floor(diff / 60);
        const secs = diff % 60;
        return mins.toString().padStart(2, "0") + ":" + secs.toString().padStart(2, "0");
    }

    async function api(endpoint, method, data) {
        const config = {
            method: method || "GET",
            headers: { "Content-Type": "application/json", Accept: "application/json" },
            credentials: "same-origin"
        };
        if (data && config.method !== "GET") config.body = JSON.stringify(data);
        const response = await fetch(API_BASE_URL + endpoint, config);
        const payload = await response.json().catch(() => ({}));
        if (!response.ok) {
            const err = new Error(payload.message || ("HTTP " + response.status));
            err.payload = payload;
            throw err;
        }
        return payload;
    }

    function collectNames() {
        const rows = document.querySelectorAll(".customer-row");
        let name = "";
        rows.forEach((row, index) => {
            const customerName = row.querySelector(".name-input").value.trim();
            if (customerName) {
                name += customerName;
                if (index < rows.length - 1) name += "\r\n";
            }
        });
        return name.trim();
    }

    function currentForm() {
        return {
            plateNumber: $("plateNumber").value.trim(),
            phoneNumber: $("phoneNumber").value.trim(),
            name: collectNames(),
            referee: $("referee").value.trim(),
            GPLX: $("GPLX").value.trim(),
            Camp: $("Camp").value.trim(),
            timedow: $("timedow").value,
            Name: collectNames()
        };
    }

    function setLoggedIn(on) {
        $("btnLogin").classList.toggle("hidden", on);
        $("btnLogout").classList.toggle("hidden", !on);
    }

    function bindRemove(row) {
        const btn = row.querySelector(".btn-remove");
        btn.addEventListener("click", function () {
            if (formLocked || cutoffLocked) return;
            row.remove();
            updateRemoveButtons();
        });
    }

    function addRow(value) {
        const container = $("customerRows");
        const row = document.createElement("div");
        row.className = "customer-row";
        row.innerHTML =
            '<div class="input-wrap"><span class="field-icon material-symbols-outlined" aria-hidden="true">badge</span><input type="text" name="name[]" class="name-input" placeholder="Nhập mã code" required></div>' +
            '<button type="button" class="btn-remove" aria-label="Xóa mã khách hàng" title="Xóa mã"><span class="material-symbols-outlined" aria-hidden="true">close</span></button>';
        row.querySelector(".name-input").value = value || "";
        bindRemove(row);
        container.appendChild(row);
        updateRemoveButtons();
        if (formLocked || cutoffLocked) setFieldsDisabled(true);
    }

    function updateRemoveButtons() {
        const rows = document.querySelectorAll(".customer-row");
        rows.forEach((row) => {
            row.querySelector(".btn-remove").style.display = rows.length === 1 ? "none" : "inline-flex";
        });
    }

    function setFieldsDisabled(disabled) {
        document.querySelectorAll("#carRegistrationForm input").forEach((input) => {
            if (input.id === "timedow" || input.id === "referee") return;
            input.disabled = disabled;
        });
        $("btnAddCustomer").disabled = disabled;
        document.querySelectorAll(".btn-remove").forEach((btn) => { btn.disabled = disabled; });
    }

    function resetResult() {
        $("statusMessage").className = "status";
        $("statusMessage").textContent = 'Vui lòng nhập thông tin và bấm "Gửi đăng ký"';
        $("queueNumber").textContent = "---";
        $("queueNumber").classList.remove("ready");
        $("ticketBadge").classList.add("hidden");
        $("outputPlate").textContent = "---";
        $("outputPhone").textContent = "---";
        $("outputDate").textContent = "---";
        $("outputTime").textContent = "---";
    }

    function resetFormFields() {
        $("customerRows").innerHTML = "";
        addRow("");
        $("plateNumber").value = "";
        $("phoneNumber").value = "";
        $("GPLX").value = "";
        $("Camp").value = "";
        $("referee").value = "0";
    }

    function stopCountdown() {
        if (countdownTimer) {
            clearInterval(countdownTimer);
            countdownTimer = null;
        }
        $("timerSection").style.display = "none";
        $("submitBtn").classList.remove("hidden");
    }

    function unlockForm() {
        formLocked = false;
        lockedPlate = "";
        if (!cutoffLocked) {
            setFieldsDisabled(false);
            $("submitBtn").disabled = false;
            $("submitBtn").textContent = "GỬI ĐĂNG KÝ";
            $("submitBtn").classList.remove("hidden");
            $("timerSection").style.display = "none";
        }
    }

    function resetPage() {
        plateLookupSeq += 1;
        if (plateLookupTimer) {
            clearTimeout(plateLookupTimer);
            plateLookupTimer = null;
        }
        stopCountdown();
        formLocked = false;
        lockedPlate = "";
        isSubmitting = false;
        resetFormFields();
        resetResult();
        sessionStorage.removeItem("fe_last_registration");
        if (cutoffLocked) {
            setFieldsDisabled(true);
            startCutoffCountdown();
        } else {
            setFieldsDisabled(false);
            $("submitBtn").disabled = false;
            $("submitBtn").textContent = "GỬI ĐĂNG KÝ";
        }
    }

    function fillProfile(profile) {
        if (!profile) return;
        const names = String(profile.customerNames || "").split(/\r?\n/).filter(Boolean);
        $("customerRows").innerHTML = "";
        (names.length ? names : [""]).forEach((name) => addRow(name));
        $("plateNumber").value = profile.plateNumber || "";
        $("phoneNumber").value = profile.phoneNumber || "";
        $("GPLX").value = profile.driverName || "";
        $("Camp").value = profile.note || "";
        setLoggedIn(true);
    }

    function updateOutput(data) {
        const queue = $("queueNumber");
        queue.textContent = data.queueNumber ? data.queueNumber.toString().padStart(3, "0") : "---";
        queue.classList.toggle("ready", !!data.queueNumber);
        $("ticketBadge").classList.toggle("hidden", !data.queueNumber);
        $("outputPlate").textContent = data.plateNumber || "---";
        $("outputPhone").textContent = data.phoneNumber || $("phoneNumber").value.trim() || "---";
        if (data.registrationTime) {
            const regTime = new Date(data.registrationTime);
            $("outputDate").textContent = regTime.toLocaleDateString("vi-VN");
            $("outputTime").textContent = regTime.toLocaleTimeString("vi-VN");
        } else {
            $("outputDate").textContent = "---";
            $("outputTime").textContent = "---";
        }
    }

    function remainingSecondsFrom(data, fallbackMinutes) {
        if (data && data.remainingTimeSeconds) return Math.max(0, parseInt(data.remainingTimeSeconds, 10) || 0);
        if (data && data.remainingTimeMinutes) return Math.max(0, Math.round(Number(data.remainingTimeMinutes) * 60));
        if (fallbackMinutes) return Math.max(0, Math.round(Number(fallbackMinutes) * 60));
        return 0;
    }

    function normalizePlate(value) {
        return String(value || "").toUpperCase().replace(/[^0-9A-Z]/g, "");
    }

    function applyActiveRegistration(data) {
        if (!data || !data.queueNumber) return false;
        showSuccess(data.message || ("Bạn đã đăng ký số " + String(data.queueNumber).padStart(3, "0")));
        updateOutput(data);
        lockedPlate = normalizePlate(data.plateNumber || $("plateNumber").value);
        const seconds = remainingSecondsFrom(data, 15);
        if (seconds > 0) startCountdownSeconds(seconds, "Bạn cần đợi trước khi gửi lại:");
        return true;
    }

    async function lookupLockedPlate(plateNumber) {
        const plate = (plateNumber || "").trim();
        if (!plate || formLocked || cutoffLocked || isSubmitting) return;
        const seq = ++plateLookupSeq;
        try {
            const active = await api(ENDPOINTS.ACTIVE + "?plateNumber=" + encodeURIComponent(plate), "GET");
            if (seq !== plateLookupSeq) return;
            if (normalizePlate($("plateNumber").value) !== normalizePlate(plate)) return;
            if (active.success && active.queueNumber) {
                active.phoneNumber = active.phoneNumber || $("phoneNumber").value.trim();
                if (!active.registrationTime && active.remainingTimeSeconds) {
                    const elapsed = Math.max(0, 15 * 60 - Number(active.remainingTimeSeconds));
                    active.registrationTime = new Date(Date.now() - elapsed * 1000).toISOString();
                }
                applyActiveRegistration(active);
            }
        } catch (err) {
            console.error(err);
        }
    }

    function schedulePlateLookup() {
        if (plateLookupTimer) clearTimeout(plateLookupTimer);
        plateLookupTimer = setTimeout(function () {
            plateLookupTimer = null;
            lookupLockedPlate($("plateNumber").value.trim());
        }, 400);
    }

    function startCountdownSeconds(remainingSeconds, label) {
        const timerSection = $("timerSection");
        const countdown = $("countdown");
        const submitBtn = $("submitBtn");
        if (countdownTimer) {
            clearInterval(countdownTimer);
            countdownTimer = null;
        }
        formLocked = true;
        setFieldsDisabled(true);
        submitBtn.disabled = true;
        submitBtn.classList.add("hidden");
        $("timerLabel").textContent = label || "Bạn cần đợi trước khi gửi lại:";
        timerSection.style.display = "flex";
        let remaining = Math.max(0, Math.floor(remainingSeconds));
        const updateCountdown = () => {
            if (remaining <= 0) {
                clearInterval(countdownTimer);
                countdownTimer = null;
                timerSection.style.display = "none";
                submitBtn.classList.remove("hidden");
                if (cutoffLocked && cutoffRemainingSeconds() > 0) {
                    startCutoffCountdown();
                    return;
                }
                cutoffLocked = false;
                unlockForm();
                return;
            }
            countdown.textContent = formatSeconds(remaining);
            remaining -= 1;
        };
        updateCountdown();
        countdownTimer = setInterval(updateCountdown, 1000);
    }

    function openModal(id) { $(id).classList.add("open"); }
    function closeModal(id) { $(id).classList.remove("open"); }

    function sanitizePlate(input) {
        input.addEventListener("input", function () {
            let value = this.value.toUpperCase().replace(/[^0-9A-Z\/]/g, "");
            this.value = value.replace(/\/+/g, "/");
        });
    }

    function sanitizePhone(input) {
        input.addEventListener("input", function () {
            this.value = this.value.replace(/[^0-9]/g, "");
        });
    }

    async function afterRegisterSuccess(form) {
        try {
            const exists = await api(ENDPOINTS.EXISTS + "?plateNumber=" + encodeURIComponent(form.plateNumber), "GET");
            if (!exists.exists) {
                $("saveError").textContent = "";
                openModal("saveModal");
                return;
            }
            const saved = await api(ENDPOINTS.SAVE, "POST", form);
            if (saved.success) setLoggedIn(true);
        } catch (err) {
            console.error(err);
        }
    }

    async function handleFormSubmit(e) {
        e.preventDefault();
        if (isSubmitting || formLocked || cutoffLocked) return;
        isSubmitting = true;
        showLoading(true);

        const form = currentForm();
        if (!form.plateNumber || !form.name) {
            showError("Vui lòng nhập tên khách hàng và biển số xe!");
            showLoading(false);
            return;
        }

        try {
            const response = await api(ENDPOINTS.REGISTER, "POST", {
                plateNumber: form.plateNumber,
                phoneNumber: form.phoneNumber,
                Name: form.name,
                Referee: form.referee,
                GPLX: form.GPLX,
                Camp: form.Camp,
                Timedow: form.timedow
            });

            if (response.success) {
                showSuccess(response.message);
                updateOutput(response);
                lockedPlate = normalizePlate(response.plateNumber || form.plateNumber);
                await afterRegisterSuccess(form);
                startCountdownSeconds(15 * 60, "Bạn cần đợi trước khi gửi lại:");
                if (window.innerWidth < 768) $("resultPanel").scrollIntoView({ behavior: "smooth", block: "start" });
            } else {
                showError(response.message);
                if (response.queueNumber) updateOutput(response);
                const seconds = remainingSecondsFrom(response, 0);
                if (seconds > 0) startCountdownSeconds(seconds, "Bạn cần đợi trước khi gửi lại:");
            }
        } catch (error) {
            let errorMessage = error.message && !String(error.message).startsWith("HTTP")
                ? error.message
                : "Có lỗi xảy ra, vui lòng thử lại sau!";
            const payload = error.payload || {};
            if (payload.message) errorMessage = payload.message;
            if (payload.queueNumber) {
                updateOutput({
                    queueNumber: payload.queueNumber,
                    plateNumber: payload.plateNumber || form.plateNumber,
                    phoneNumber: payload.phoneNumber || form.phoneNumber,
                    registrationTime: payload.registrationTime
                });
            }
            const seconds = remainingSecondsFrom(payload, 0);
            if (seconds > 0) startCountdownSeconds(seconds, "Bạn cần đợi trước khi gửi lại:");
            else if (String(errorMessage).includes("15 phút") || String(errorMessage).includes("đợi")) {
                const match = String(errorMessage).match(/(\d+)\s*phút/);
                if (match) startCountdownSeconds(parseInt(match[1], 10) * 60, "Bạn cần đợi trước khi gửi lại:");
            } else if (String(error.message || "").includes("Rate limit")) {
                errorMessage = "Bạn đang gửi quá nhanh, vui lòng đợi rồi thử lại!";
            }
            showError(errorMessage);
        } finally {
            if (!formLocked && !cutoffLocked && !countdownTimer) showLoading(false);
            else isSubmitting = false;
        }
    }

    function cutoffRemainingSeconds() {
        const viewBagTime = window.RESET_TIME || "";
        const parts = viewBagTime.split(/[/ :]/);
        if (parts.length < 6) return 0;
        const today = new Date();
        const target = new Date(today.getFullYear(), today.getMonth(), today.getDate(), parts[3], parts[4], parts[5]);
        return Math.floor((target - new Date()) / 1000);
    }

    function startCutoffCountdown() {
        cutoffLocked = true;
        startCountdownSeconds(Math.max(0, cutoffRemainingSeconds()), "Đăng ký tạm khóa đến giờ mở lại:");
        formLocked = false;
    }

    async function restoreSession() {
        try {
            const session = await api(ENDPOINTS.SESSION, "GET");
            setLoggedIn(!!(session.success && session.profile));
        } catch (err) {
            setLoggedIn(false);
        }
    }

    document.addEventListener("DOMContentLoaded", async function () {
        $("carRegistrationForm").addEventListener("submit", handleFormSubmit);
        $("btnAddCustomer").addEventListener("click", function () {
            if (formLocked || cutoffLocked) return;
            addRow("");
        });
        document.querySelectorAll(".customer-row").forEach(bindRemove);
        sanitizePlate($("plateNumber"));
        sanitizePlate($("loginPlate"));
        sanitizePhone($("phoneNumber"));
        sanitizePhone($("loginPhone"));
        $("plateNumber").addEventListener("input", schedulePlateLookup);
        $("plateNumber").addEventListener("blur", function () {
            lookupLockedPlate($("plateNumber").value.trim());
        });

        $("btnLogin").addEventListener("click", function () {
            $("loginError").textContent = "";
            openModal("loginModal");
        });
        $("btnLoginCancel").addEventListener("click", function () { closeModal("loginModal"); });
        $("btnLoginSubmit").addEventListener("click", async function () {
            $("loginError").textContent = "";
            try {
                const result = await api(ENDPOINTS.LOGIN, "POST", {
                    plateNumber: $("loginPlate").value.trim(),
                    phoneNumber: $("loginPhone").value.trim()
                });
                if (!result.success) {
                    $("loginError").textContent = result.message || "Biển số hoặc số điện thoại không đúng.";
                    return;
                }
                fillProfile(result.profile);
                closeModal("loginModal");
                await lookupLockedPlate(result.profile.plateNumber);
            } catch (err) {
                $("loginError").textContent = "Biển số hoặc số điện thoại không đúng.";
            }
        });
        $("btnLogout").addEventListener("click", async function () {
            try {
                await api(ENDPOINTS.LOGOUT, "POST", {});
            } catch (err) {
                console.error(err);
            }
            setLoggedIn(false);
            resetPage();
        });
        $("btnSaveNo").addEventListener("click", function () { closeModal("saveModal"); });
        $("btnSaveYes").addEventListener("click", async function () {
            const form = currentForm();
            if (!form.phoneNumber) {
                $("saveError").textContent = "Cần số điện thoại để lưu biển số cho lần sau.";
                return;
            }
            const saved = await api(ENDPOINTS.SAVE, "POST", form);
            if (!saved.success) {
                $("saveError").textContent = saved.message || "Chưa lưu được thông tin.";
                return;
            }
            setLoggedIn(true);
            closeModal("saveModal");
        });

        const reset = window.RESET_TIME || "";
        $("timedow").value = reset;
        resetPage();
        const parts = reset.split(/[/ :]/);
        if (parts.length >= 6) {
            const today = new Date();
            const targetDate = new Date(today.getFullYear(), today.getMonth(), today.getDate(), parts[3], parts[4], parts[5]);
            const checkTime = new Date(targetDate.getTime() - 5 * 60 * 1000);
            if (new Date() >= checkTime && new Date() < targetDate) startCutoffCountdown();
        }

        await restoreSession();
        updateRemoveButtons();
    });
})();
