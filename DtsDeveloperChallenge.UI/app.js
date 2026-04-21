const API_BASE = "http://localhost:5077";
const API_URL = `${API_BASE}/api/tasks`;

const elements = {
  apiStatus: document.getElementById("api-status"),
  createForm: document.getElementById("create-form"),
  refreshBtn: document.getElementById("refresh-btn"),
  taskTable: document.getElementById("task-table"),
  emptyState: document.getElementById("empty-state"),
  editSection: document.getElementById("edit-section"),
  editForm: document.getElementById("edit-form"),
  cancelEdit: document.getElementById("cancel-edit"),
  editId: document.getElementById("edit-id"),
  editTaskTitle: document.getElementById("edit-task-title"),
  editStatus: document.getElementById("edit-status"),
};

const toIso = (value) => {
  if (!value) return null;
  const date = new Date(value);
  return date.toISOString();
};

const toLocalInput = (iso) => {
  if (!iso) return "";
  const date = new Date(iso);
  const pad = (n) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
};

const statusClass = (status) => {
  if (!status) return "pending";
  const normalized = status.toLowerCase();
  if (normalized.includes("progress")) return "in-progress";
  if (normalized.includes("complete")) return "completed";
  return "pending";
};

async function checkApi() {
  try {
    const response = await fetch(API_URL, { method: "GET" });
    if (response.ok) {
      elements.apiStatus.textContent = "API: Connected";
      elements.apiStatus.style.background = "#dcfce7";
      elements.apiStatus.style.color = "#166534";
    } else {
      throw new Error("API not ready");
    }
  } catch (error) {
    elements.apiStatus.textContent = "API: Not connected";
    elements.apiStatus.style.background = "#fee2e2";
    elements.apiStatus.style.color = "#991b1b";
  }
}

async function fetchTasks() {
  const response = await fetch(API_URL);
  if (!response.ok) throw new Error("Failed to fetch tasks");
  return response.json();
}

async function createTask(payload) {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload),
  });
  if (!response.ok) throw new Error("Failed to create task");
  return response.json();
}

async function updateTaskStatus(id, status) {
  const response = await fetch(`${API_URL}/${id}/status`, {
    method: "PATCH",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ status }),
  });
  if (!response.ok) throw new Error("Failed to update status");
  return response.json();
}

async function deleteTask(id) {
  const response = await fetch(`${API_URL}/${id}`, { method: "DELETE" });
  if (!response.ok) throw new Error("Failed to delete task");
}

function renderTasks(tasks) {
  elements.taskTable.innerHTML = "";
  if (!tasks.length) {
    elements.emptyState.hidden = false;
    return;
  }
  elements.emptyState.hidden = true;

  tasks.forEach((task) => {
    const wrapper = document.createElement("div");
    wrapper.className = "task";

    const meta = document.createElement("div");
    meta.innerHTML = `
      <div class="task-title">${task.title}</div>
      <div class="task-meta">${task.description || "No description"}</div>
    `;

    const status = document.createElement("div");
    status.innerHTML = `
      <span class="badge ${statusClass(task.status)}">${task.status || "Pending"}</span>
    `;

    const due = document.createElement("div");
    const dueDate = task.dueDate ? new Date(task.dueDate) : null;
    due.innerHTML = `
      <div class="task-meta">Due</div>
      <div>${dueDate ? dueDate.toLocaleString() : "Not set"}</div>
    `;

    const actions = document.createElement("div");
    actions.className = "task-actions";

    const editBtn = document.createElement("button");
    editBtn.className = "btn";
    editBtn.textContent = "Edit";
    editBtn.addEventListener("click", () => startEdit(task));

    const statusBtn = document.createElement("button");
    statusBtn.className = "btn";
    statusBtn.textContent = "Next Status";
    statusBtn.addEventListener("click", async () => {
      const next = nextStatus(task.status);
      await updateTaskStatus(task.id, next);
      await refresh();
    });

    const deleteBtn = document.createElement("button");
    deleteBtn.className = "btn danger";
    deleteBtn.textContent = "Delete";
    deleteBtn.addEventListener("click", async () => {
      if (!confirm("Delete this task?")) return;
      await deleteTask(task.id);
      await refresh();
    });

    actions.append(editBtn, statusBtn, deleteBtn);
    wrapper.append(meta, status, due, actions);
    elements.taskTable.append(wrapper);
  });
}

function nextStatus(current) {
  const order = ["Pending", "In Progress", "Completed"];
  const index = order.findIndex((item) => item.toLowerCase() === (current || "pending").toLowerCase());
  return order[(index + 1) % order.length];
}

function startEdit(task) {
  elements.editSection.hidden = false;
  elements.editId.value = task.id;
  elements.editTaskTitle.value = task.title;
  elements.editStatus.value = task.status || "Pending";
  window.scrollTo({ top: elements.editSection.offsetTop - 20, behavior: "smooth" });
}

function endEdit() {
  elements.editSection.hidden = true;
  elements.editForm.reset();
}

async function refresh() {
  const tasks = await fetchTasks();
  renderTasks(tasks);
}

elements.createForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  const formData = new FormData(event.target);
  const payload = {
    title: formData.get("title"),
    description: formData.get("description") || null,
    status: formData.get("status"),
    dueDate: toIso(formData.get("dueDate")),
  };
  await createTask(payload);
  event.target.reset();
  await refresh();
});

elements.refreshBtn.addEventListener("click", refresh);

elements.editForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  await updateTaskStatus(elements.editId.value, elements.editStatus.value);
  endEdit();
  await refresh();
});

elements.cancelEdit.addEventListener("click", endEdit);

checkApi();
refresh();
