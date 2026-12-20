
document.addEventListener("DOMContentLoaded", function () {

    const modal = document.getElementById("eventModal");
    const addButton = document.querySelector(".add-event-button");
    const closeButton = document.getElementById("closeEventModal");
    const cancelButton = document.getElementById("cancelEvent");
    const eventForm = document.getElementById("eventForm");
    const scheduleDate = document.getElementById("scheduleDate");

    const modalTitle = document.getElementById("modalTitle");
    const saveButton = document.getElementById("saveEvent");
    const deleteButton = document.getElementById("deleteEvent");

    const titleInput = document.getElementById("eventTitle");
    const categoryInput = document.getElementById("eventCategory");
    const dateInput = document.getElementById("eventDate");
    const timeInput = document.getElementById("eventTime");
    const locationInput = document.getElementById("eventLocation");
    const notesInput = document.getElementById("eventNotes");

    if (!modal || !addButton) return;

    let selectedEvent = null;

    // פתיחת חלונית להוספת פעילות חדשה

    addButton.addEventListener("click", function () {

        selectedEvent = null;

        eventForm.reset();

        modalTitle.textContent = "הוספת פעילות חדשה";
        saveButton.textContent = "שמירת פעילות";

        deleteButton.hidden = true;

        dateInput.value = scheduleDate.value;

        modal.showModal();
    });


    // פתיחת חלונית לעריכת פעילות קיימת

    document.querySelectorAll(".schedule-event")
        .forEach(function (eventButton) {

            eventButton.addEventListener("click", function () {

                selectedEvent = eventButton;

                eventForm.reset();

                modalTitle.textContent = "עריכת פעילות";
                saveButton.textContent = "שמירת שינויים";

                deleteButton.hidden = false;

                titleInput.value =
                    eventButton.querySelector("h3").textContent.trim();

                locationInput.value =
                    eventButton.querySelector("p").textContent.trim();

                timeInput.value =
                    eventButton.closest(".schedule-row")
                        .querySelector(".schedule-time")
                        .textContent.trim();

                dateInput.value = scheduleDate.value;

                // זיהוי סוג הפעילות

                if (eventButton.classList.contains("air-event")) {

                    categoryInput.value = "air";

                } else if (eventButton.classList.contains("oil-event")) {

                    categoryInput.value = "oil";

                } else {

                    categoryInput.value = "general";
                }

                notesInput.value = "";

                modal.showModal();

            });

        });


    // סגירת החלונית

    closeButton.addEventListener("click", function () {
        modal.close();
    });

    cancelButton.addEventListener("click", function () {
        modal.close();
    });


    // שמירה זמנית לצורך בדיקה

    eventForm.addEventListener("submit", function (event) {

        event.preventDefault();

        if (selectedEvent) {

            alert("השינויים יישמרו לאחר חיבור לבסיס הנתונים.");

        } else {

            alert("הפעילות תישמר לאחר חיבור לבסיס הנתונים.");
        }

        modal.close();

    });


    // מחיקת פעילות - בדיקה זמנית

    deleteButton.addEventListener("click", function () {

        if (!selectedEvent) return;

        const approved = confirm(
            "האם את/ה בטוח/ה שברצונך למחוק את הפעילות?"
        );

        if (approved) {

            alert("המחיקה תתבצע לאחר חיבור לבסיס הנתונים.");

            modal.close();
        }

    });

});
