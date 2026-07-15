let currentTab = 0;

const tabs = document.querySelectorAll(".tab-content");
const steps = document.querySelectorAll(".step");
const lines = document.querySelectorAll(".line");

showTab(currentTab);

function showTab(index) {

    tabs.forEach((tab, i) => {
        tab.classList.remove("active");

        if (i === index) {
            tab.classList.add("active");
        }
    });

    steps.forEach((step, i) => {

        if (i <= index) {
            step.classList.add("active");
        }
        else {
            step.classList.remove("active");
        }

    });

    lines.forEach((line, i) => {

        if (i < index) {
            line.classList.add("active");
        }
        else {
            line.classList.remove("active");
        }

    });

}

document.querySelectorAll(".next-btn")
    .forEach(btn => {

        btn.addEventListener("click", () => {

            if (currentTab < tabs.length - 1) {

                currentTab++;
                showTab(currentTab);

                window.scrollTo({
                    top: 0,
                    behavior: "smooth"
                });

            }

        });

    });

document.querySelectorAll(".prev-btn")
    .forEach(btn => {

        btn.addEventListener("click", () => {

            if (currentTab > 0) {

                currentTab--;
                showTab(currentTab);

                window.scrollTo({
                    top: 0,
                    behavior: "smooth"
                });

            }

        });

    });

document.querySelectorAll(".save-btn")
    .forEach(btn => {

        btn.addEventListener("click", () => {

            Swal.fire({
                icon: "success",
                title: "Saved Successfully",
                text: "Your data has been saved.",
                confirmButtonColor: "#2563eb"
            });

        });

    });

document.getElementById("wizardForm")
    .addEventListener("submit", function (e) {

        e.preventDefault();

        Swal.fire({
            icon: "success",
            title: "Application Submitted",
            text: "Your admission form submitted successfully.",
            confirmButtonColor: "#10b981"
        });

    });