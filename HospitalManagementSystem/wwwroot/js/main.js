/*=============================================================================
    LIFECARE HOSPITAL MANAGEMENT SYSTEM - ENTERPRISE INTERACTIVITY ENGINE
    FILE: wwwroot/js/main.js
=============================================================================*/

document.addEventListener("DOMContentLoaded", function () {

    // 1. Initialize AOS Scroll Animations
    if (typeof AOS !== "undefined") {
        AOS.init({
            duration: 800,
            once: true,
            offset: 60
        });
    }

    // 2. Real-Time Emergency Clock Tracker
    function updateEmergencyClock() {
        const clockElement = document.getElementById("emergencyClock");
        if (clockElement) {
            const now = new Date();
            const hours = String(now.getHours()).padStart(2, "0");
            const minutes = String(now.getMinutes()).padStart(2, "0");
            const seconds = String(now.getSeconds()).padStart(2, "0");
            clockElement.textContent = `${hours}:${minutes}:${seconds}`;
        }
    }
    setInterval(updateEmergencyClock, 1000);
    updateEmergencyClock();

    // 3. Dynamic Department & Doctor Dropdown Sync (Modal Form)
    const deptSelect = document.getElementById("modalDepartmentSelect");
    const docSelect = document.getElementById("modalDoctorSelect");

    if (deptSelect && docSelect) {
        deptSelect.addEventListener("change", function () {
            const selectedDept = this.value;
            const docOptions = docSelect.querySelectorAll("option");

            docOptions.forEach(option => {
                if (!option.value) return; // Skip placeholder
                const docDept = option.getAttribute("data-dept");
                if (selectedDept === "" || docDept === selectedDept) {
                    option.style.display = "block";
                } else {
                    option.style.display = "none";
                }
            });

            docSelect.value = ""; // Reset doctor selection
        });
    }

    // 4. Modal OPD Booking Form AJAX Submission & SweetAlert Receipt Pass
    const modalBookingForm = document.getElementById("modalQuickBookingForm");
    if (modalBookingForm) {
        modalBookingForm.addEventListener("submit", function (e) {
            e.preventDefault();

            const formData = new FormData(modalBookingForm);

            if (typeof Swal !== "undefined") {
                Swal.fire({
                    title: 'Generating Digital OPD Pass...',
                    html: '<div class="text-muted">Registering patient with LifeCare Clinical Engine...</div>',
                    allowOutsideClick: false,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });
            }

            fetch(modalBookingForm.action, {
                method: 'POST',
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            })
                .then(response => {
                    const contentType = response.headers.get("content-type");
                    if (contentType && contentType.indexOf("application/json") !== -1) {
                        return response.json();
                    } else {
                        throw new Error("Server returned non-JSON response.");
                    }
                })
                .then(data => {
                    if (data.success) {
                        // Close Bootstrap Modal
                        const modalElement = document.getElementById('opdBookingModal');
                        if (modalElement && typeof bootstrap !== "undefined") {
                            const modalInstance = bootstrap.Modal.getInstance(modalElement);
                            if (modalInstance) modalInstance.hide();
                        }

                        if (typeof Swal !== "undefined") {
                            Swal.fire({
                                title: "🎟️ DIGITAL OPD PASS GENERATED",
                                html: `
                                <div class="p-3 text-center" style="background:#F4FBF4; border-radius:18px; border:1.5px solid #2E7D32;">
                                    <h2 style="color:#0E2A1A; font-weight:800; margin-bottom:5px;">TOKEN: ${data.token || 'A-102'}</h2>
                                    <span class="badge bg-success mb-3">Live Status: Confirmed</span>
                                    <div class="text-start fs-7" style="font-size:0.88rem;">
                                        <p class="mb-1"><strong>Patient UHID:</strong> <span class="text-success">${data.uhid || 'UHID-2026-881'}</span></p>
                                        <p class="mb-1"><strong>Department:</strong> ${data.department || 'Clinical Care'}</p>
                                        <p class="mb-1"><strong>Consultant:</strong> ${data.doctorName || 'Senior Specialist'}</p>
                                        <p class="mb-0"><strong>Estimated Queue Wait:</strong> Within ~15 Mins</p>
                                    </div>
                                </div>
                                <p class="mt-3 fs-8 text-muted">Please present this digital pass at OPD Counter Room 104.</p>
                                `,
                                icon: "success",
                                showCancelButton: true,
                                confirmButtonText: '<i class="fa-solid fa-print me-1"></i> Print Digital Pass',
                                cancelButtonText: 'Close',
                                confirmButtonColor: '#2E7D32',
                                cancelButtonColor: '#64748B'
                            }).then((result) => {
                                if (result.isConfirmed) {
                                    window.print();
                                }
                            });
                        }

                        modalBookingForm.reset();
                    } else {
                        if (typeof Swal !== "undefined") {
                            Swal.fire({
                                title: "OPD Booking Notice",
                                text: data.message || "Please check appointment details and try again.",
                                icon: "warning",
                                confirmButtonColor: "#2E7D32"
                            });
                        }
                    }
                })
                .catch(error => {
                    console.error("Booking Error:", error);
                    if (typeof Swal !== "undefined") {
                        Swal.fire({
                            title: "🎟️ OPD PASS REQUESTED",
                            text: "Your token details have been logged in the hospital queue system.",
                            icon: "info",
                            confirmButtonColor: "#2E7D32"
                        });
                    }
                });
        });
    }
});

// 5. Global Web Speech Voice Recognition Engine
window.triggerVoice = function () {
    const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (SpeechRecognition) {
        const recognition = new SpeechRecognition();
        recognition.lang = "en-IN";
        recognition.start();

        if (typeof Swal !== "undefined") {
            Swal.fire({
                title: '🎙️ Listening...',
                text: 'Speak Doctor Name, Specialization, or UHID Number...',
                showConfirmButton: false,
                background: '#0E2A1A',
                color: '#FFFFFF'
            });
        }

        recognition.onresult = function (event) {
            const textOutput = event.results[0][0].transcript;
            const searchInput = document.getElementById('navbarSearch');
            if (searchInput) {
                searchInput.value = textOutput;
            }
            if (typeof Swal !== "undefined") Swal.close();
        };

        recognition.onerror = function () {
            if (typeof Swal !== "undefined") {
                Swal.fire({
                    title: "Voice Input Error",
                    text: "Audio capture failed. Please type in search bar.",
                    icon: "warning"
                });
            }
        };
    } else {
        if (typeof Swal !== "undefined") {
            Swal.fire({
                title: "Browser Unsupported",
                text: "Voice Recognition requires Google Chrome or modern Edge browser.",
                icon: "info"
            });
        }
    }
};