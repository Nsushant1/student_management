// Highlight the sidebar link matching the first URL segment ("", "students", ...).
const current = window.location.pathname.toLowerCase().split("/")[1] || "";
document.querySelectorAll(".sidebar .nav-link").forEach(link => {
    const target = link.getAttribute("href").toLowerCase().split("/")[1] || "";
    if (target === current && target !== "" || (target === "" && current === "")) {
        link.classList.add("active");
    }
});

// Success alerts close themselves after 5 seconds.
setTimeout(() => {
    document.querySelectorAll(".alert-dismissible").forEach(el => {
        bootstrap.Alert.getOrCreateInstance(el).close();
    });
}, 5000);
