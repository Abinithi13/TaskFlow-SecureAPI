// Update this URL if your API runs on a different address.
const API = "http://localhost:5000/api";
const $ = (id) => document.getElementById(id);
let categories = [], statuses = [], currentStatus = "";

async function request(path, options = {}) {
  const response = await fetch(`${API}${path}`, {
    ...options,
    headers: { "Content-Type": "application/json", ...(options.headers || {}) }
  });
  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try { const body = await response.json(); message = body.error || body.title || message; } catch {}
    throw new Error(message);
  }
  if (response.status === 204) return null;
  return response.json();
}
function showMessage(text, isError = true) {
  $("message").textContent = text;
  $("message").style.color = isError ? "#b34b4b" : "#238553";
}
function fillSelect(element, items, idKey, nameKey, includeAll = false) {
  element.innerHTML = includeAll ? '<option value="">All</option>' : "";
  items.forEach(item => {
    const option = document.createElement("option");
    option.value = item[idKey]; option.textContent = item[nameKey];
    element.appendChild(option);
  });
}
async function loadLookups() {
  [categories, statuses] = await Promise.all([request("/categories"), request("/statuses")]);
  fillSelect($("categoryFilter"), categories, "categoryId", "categoryName", true);
  fillSelect($("statusFilter"), statuses, "statusId", "statusName", true);
  fillSelect($("categoryId"), categories, "categoryId", "categoryName");
  fillSelect($("statusId"), statuses, "statusId", "statusName");
}
async function loadDashboard() {
  const d = await request("/tasks/dashboard");
  $("totalCount").textContent = d.total;
  $("pendingCount").textContent = d.pending;
  $("progressCount").textContent = d.inProgress;
  $("completedCount").textContent = d.completed;
}
function safe(value) {
  return String(value ?? "").replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
}
async function loadTasks() {
  try {
    const params = new URLSearchParams();
    if ($("searchInput").value.trim()) params.set("search", $("searchInput").value.trim());
    if ($("categoryFilter").value) params.set("categoryId", $("categoryFilter").value);
    if ($("statusFilter").value) params.set("statusId", $("statusFilter").value);
    if (currentStatus) params.set("statusId", currentStatus);
    const tasks = await request(`/tasks?${params}`);
    $("taskRows").innerHTML = tasks.length ? tasks.map(t => {
      const statusClass = t.statusName.toLowerCase().replaceAll(" ", "-");
      return `<tr>
        <td><div class="task-title">${safe(t.title)}</div><div class="task-desc">${safe(t.description || "")}</div></td>
        <td>${safe(t.categoryName)}</td><td><span class="pill ${safe(statusClass)}">${safe(t.statusName)}</span></td>
        <td>${t.dueDate ? new Date(t.dueDate).toLocaleDateString() : "—"}</td>
        <td><div class="actions"><button class="action" data-edit="${t.taskId}">Edit</button><button class="action delete" data-delete="${t.taskId}">Delete</button></div></td>
      </tr>`;
    }).join("") : '<tr><td colspan="5" class="empty">No tasks found. Create your first task.</td></tr>';
    $("taskRows").querySelectorAll("[data-edit]").forEach(b => b.addEventListener("click", () => editTask(Number(b.dataset.edit))));
    $("taskRows").querySelectorAll("[data-delete]").forEach(b => b.addEventListener("click", () => deleteTask(Number(b.dataset.delete))));
    showMessage("");
    await loadDashboard();
  } catch (error) { showMessage(error.message); }
}
function openNewTask() {
  $("taskForm").reset(); $("taskId").value = "";
  $("dialogTitle").textContent = "Create a task";
  $("taskDialog").showModal();
}
async function editTask(id) {
  try {
    const t = await request(`/tasks/${id}`);
    $("taskId").value = t.taskId; $("title").value = t.title;
    $("description").value = t.description || ""; $("categoryId").value = t.categoryId;
    $("statusId").value = t.statusId;
    $("dueDate").value = t.dueDate ? t.dueDate.slice(0, 10) : "";
    $("dialogTitle").textContent = "Edit task";
    $("taskDialog").showModal();
  } catch (error) { showMessage(error.message); }
}
async function deleteTask(id) {
  if (!confirm("Delete this task? This action cannot be undone.")) return;
  try { await request(`/tasks/${id}`, { method: "DELETE" }); showMessage("Task deleted.", false); await loadTasks(); }
  catch (error) { showMessage(error.message); }
}
$("taskForm").addEventListener("submit", async event => {
  event.preventDefault();
  const id = $("taskId").value;
  const payload = {
    title: $("title").value.trim(), description: $("description").value.trim() || null,
    categoryId: Number($("categoryId").value), statusId: Number($("statusId").value),
    dueDate: $("dueDate").value || null
  };
  try {
    await request(id ? `/tasks/${id}` : "/tasks", { method: id ? "PUT" : "POST", body: JSON.stringify(payload) });
    $("taskDialog").close(); showMessage(id ? "Task updated." : "Task created.", false); await loadTasks();
  } catch (error) { showMessage(error.message); }
});
$("newTaskBtn").addEventListener("click", openNewTask);
$("closeDialog").addEventListener("click", () => $("taskDialog").close());
$("cancelBtn").addEventListener("click", () => $("taskDialog").close());
["searchInput", "categoryFilter", "statusFilter"].forEach(id => $(id).addEventListener(id === "searchInput" ? "input" : "change", loadTasks));
$("allNav").addEventListener("click", () => { currentStatus = ""; $("statusFilter").value = ""; loadTasks(); });
$("pendingNav").addEventListener("click", () => setQuickStatus("Pending"));
$("progressNav").addEventListener("click", () => setQuickStatus("In Progress"));
$("completedNav").addEventListener("click", () => setQuickStatus("Completed"));
function setQuickStatus(name) {
  const status = statuses.find(s => s.statusName.toLowerCase() === name.toLowerCase());
  if (!status) return showMessage(`Create the "${name}" status first.`);
  currentStatus = status.statusId; $("statusFilter").value = ""; loadTasks();
}
(async function init() {
  try { await loadLookups(); await loadTasks(); }
  catch (error) { showMessage(error.message); }
})();
