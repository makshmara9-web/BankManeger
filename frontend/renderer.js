const API = "http://localhost:5119";
const $ = (id) => document.getElementById(id);

function show(screen) {
  for (const a of ["loginScreen", "registerScreen", "mainScreen"])
    $(a).style.display = a === screen ? "" : "none";
}

async function post(path, data) {
  const r = await fetch(`${API}${path}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
  const body = r.json().catch(() => ({}));
  if (!r.ok) throw new Error(body.error || "Ошибка сервера " + r.status);
  return body;
}

async function GetClient(id) {
  const r = await fetch(`${API}/api/BankClient/${id}`);
  if (!r.ok) throw new Error("Клиент не найден код(" + r.status + ")");
  return await r.json();
}

const names = { firstName: "Имя", lastName: "Фамилия", hbd: "Дата рождения" };

$("firstregist").onclick = () => show("registerScreen");

$("login").onclick = async () => {
  $("loginError").textContent = "";
  try {
    const { clientId } = await post("/api/auth/login", {
      login: $("nameforauthorization").value,
      password: $("passwordforauthorization").value,
    });

    $("passwordforauthorization").value = "";

    sessionStorage.setItem("clientId", clientId);
    window.location.href = "Person.html";
  } catch (e) {
    $("loginError").textContent = e.message;
  }
};
$("secondregist").onclick = async () => {
  $("regError").textContent = "";
  try {
    await post("/api/auth/register", {
      firstName: $("nameregist").value,
      lastname: $("lastnameregist").value,
      Patronymic: $("patronymicregist").value,
      login: $("loginregist").value,
      password: $("passwordregist").value,
      hbd: $("hbdregist").value,
    });
    show("loginScreen");
  } catch (e) {
    $("regError").textContent = e.message;
  }
};

$("logoutBtn").onclick = () => {
  $("result").innerHTML = "";
  show("loginScreen");
};
