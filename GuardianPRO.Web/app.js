const API = "http://localhost:5000/api";
let groupText = "";

// вход
async function login() {
    let login = document.getElementById("loginInput").value;
    let pass = document.getElementById("passwordInput").value;

    let res = await fetch(`${API}/Auth/login?login=${login}&password=${pass}`, { method: "POST" });
    if (!res.ok) {
        document.getElementById("loginError").textContent = "Неверный логин или пароль";
        return;
    }
    saveAndShow(await res.json());
}

// регистрация
async function register() {
    let p = new URLSearchParams({
        surname: document.getElementById("regSurname").value,
        name: document.getElementById("regName").value,
        email: document.getElementById("regEmail").value,
        birth: document.getElementById("regBirth").value,
        passportSeries: document.getElementById("regSeries").value,
        passportNumber: document.getElementById("regNumber").value,
        login: document.getElementById("regLogin").value,
        password: document.getElementById("regPassword").value
    });

    let res = await fetch(`${API}/Auth/register?${p}`, { method: "POST" });
    if (!res.ok) {
        document.getElementById("regError").textContent = await res.text();
        return;
    }
    saveAndShow(await res.json());
}

function saveAndShow(user) {
    localStorage.setItem("user", JSON.stringify(user));
    if (!document.getElementById("authBlock")) return;
    document.getElementById("authBlock").classList.add("hidden");
    document.getElementById("menuBlock").classList.remove("hidden");
    document.getElementById("userInfo").innerHTML = `${user.surname} ${user.name} <button onclick="logout()">Выйти</button>`;
}

// выход из аккаунта
function logout() {
    localStorage.removeItem("user");
    location.reload();
}

// списки подразделений и сотрудников
async function loadDepartments() {
    let dep = document.getElementById("departmentSelect");
    if (!dep) return;

    let list = await (await fetch(`${API}/Auth/departments`)).json();
    list.forEach(d => dep.innerHTML += `<option value="${d.id}">${d.name}</option>`);
    loadEmployees();
}

// сотрудники
async function loadEmployees() {
    let depId = document.getElementById("departmentSelect").value;
    let list = await (await fetch(`${API}/Auth/employees?departmentId=${depId}`)).json();
    let emp = document.getElementById("employeeSelect");
    emp.innerHTML = "";
    list.forEach(e => emp.innerHTML += `<option value="${e.id}">${e.surname} ${e.name}</option>`);
}

let visitors = [];

function addVisitor() {
    let fio = document.getElementById("visFio").value.trim();
    let contact = document.getElementById("visContact").value.trim();
    if (!fio) return alert("Введите ФИО посетителя!");

    visitors.push(`${visitors.length + 1}. ${fio} (${contact})`);
    document.getElementById("visFio").value = "";
    document.getElementById("visContact").value = "";
    document.getElementById("visitorsList").innerHTML = visitors.map(v => `<div>${v}</div>`).join("");
}

function clearForm() {
    document.querySelectorAll("input").forEach(i => i.value = "");
    visitors = [];
    let listBox = document.getElementById("visitorsList");
    if (listBox) listBox.innerHTML = "";
    document.getElementById("statusMsg").textContent = "";
}

// отправка заявки
async function sendRequest(type) {
    let pdf = document.getElementById("pdfFile").files[0];
    if (!pdf) return alert("Прикрепите скан паспорта (.pdf)!");

    let fd = new FormData();
    let fields = ["visitDate", "endDate", "purpose", "surname", "name", "patronymic", "phone", "email", "organization", "note", "birth", "passportSeries", "passportNumber"];
    fields.forEach(id => fd.append(id, document.getElementById(id).value));

    fd.append("employeeId", document.getElementById("employeeSelect").value);
    fd.append("passportScan", pdf);

    if (type === "personal") {
        let photoInput = document.getElementById("photoFile");
        if (photoInput && photoInput.files[0]) fd.append("photo", photoInput.files[0]);
    } else {
        if (visitors.length < 5) return alert("В группе должно быть минимум 5 человек!");
        fd.append("visitorsList", visitors.join(" | "));
    }

    let res = await fetch(`${API}/Requests/${type}`, { method: "POST", body: fd });
    let msg = document.getElementById("statusMsg");
    msg.style.color = res.ok ? "green" : "red";
    msg.textContent = await res.text();
}

// Автозапуск
let user = localStorage.getItem("user");
if (user) saveAndShow(JSON.parse(user));
loadDepartments();
