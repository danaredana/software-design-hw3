const form = document.getElementById("lookup");
const input = document.getElementById("submission-id");
const button = form.querySelector("button");
const message = document.getElementById("message");
const report = document.getElementById("report");
const result = document.getElementById("result");
const details = document.getElementById("details");
const reportId = document.getElementById("report-id");
const studentId = document.getElementById("student-id");
const checkedAt = document.getElementById("checked-at");

async function loadStudentId(submissionUrl) {
    try {
        const response = await fetch(submissionUrl);
        return response.ok ? (await response.json()).studentId : null;
    } catch {
        return null;
    }
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const id = input.value;
    const url = new URL(window.location.href);
    url.searchParams.set("id", id);
    history.replaceState(null, "", url);

    report.hidden = true;
    message.textContent = "Загружаем отчёт…";
    button.disabled = true;

    const submissionUrl = `/submissions/${encodeURIComponent(id)}`;
    const student = loadStudentId(submissionUrl);

    try {
        const response = await fetch(`${submissionUrl}/report`);
        if (response.status === 404) {
            message.textContent = "Готовый отчёт для этой сдачи не найден.";
            return;
        }

        if (!response.ok)
            throw new Error("Report request failed");

        const data = await response.json();
        result.dataset.result = data.success ? "passed" : "failed";
        result.textContent = data.success ? "Проверка пройдена" : "Проверка не пройдена";
        details.textContent = data.details;
        reportId.textContent = data.submissionId;
        studentId.textContent = "Загружается…";
        checkedAt.dateTime = data.checkedAt;
        checkedAt.textContent = new Date(data.checkedAt).toLocaleString("ru-RU");
        message.textContent = "";
        report.hidden = false;
        studentId.textContent = (await student) ?? "Недоступен";
    } catch {
        message.textContent = "Не удалось загрузить отчёт. Повторите запрос.";
    } finally {
        button.disabled = false;
    }
});

const requestedId = new URLSearchParams(window.location.search).get("id");
if (requestedId) {
    input.value = requestedId;
    form.requestSubmit();
}
