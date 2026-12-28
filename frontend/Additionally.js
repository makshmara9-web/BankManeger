const API = "http://localhost:5119";
const $ = (id) => document.getElementById(id);

const clientid = sessionStorage.getItem("clientId");

if (!clientid) window.location.href = "index.html";

async function post(poth, data) {
  const r = await fetch(`${API}/${poth}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });

  const body = await r.json().catch(() => ({}));

  if (!r.ok) throw new Error(body.error || "Ошибка сервера " + r.status);

  return body;
}

$("BtnAdditianallyinfo").onclick = async () => {
  try {
    post("api/AditionaL/aditional", {
      Id: clientid,
      HomeAddres: $("HomeAddresData").value,
      Email: $("EmailData").value,
      PhoneNumber: $("PhoneNumberData").value,
      Work: $("WordData").value,
      MonthlyIncome: $("IncomeData").value,
    });
  } catch (error) {
    $("CreditErrorData").textContent = e.message;
  }
};

async function LoadDashboard() {
  const r = await fetch(`${API}/api/Dashboard/${clientid}`);

  if (!r.ok) {
    throw new Error("Ошибка " + r.Error);
  }

  const d = await r.json();

  $("LastNameData").value = d.lastName;
  $("FirstNameData").value = d.firstName;
  $("PreditorNameData").value = d.patronymic;
}

LoadDashboard().catch((e) => console.error(e));

$("logoutBtn").onclick = () => {
  sessionStorage.removeItem("clientId");
  window.location.href = "index.html";
};
