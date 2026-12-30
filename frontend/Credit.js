const API = "http://localhost:5119";
const $ = (id) => document.getElementById(id);

const clientid = sessionStorage.getItem("clientId");

const POLL_INTERVAL_MS = 3000; // для перезагрузки страницы

if (!clientid) window.location.href = "index.html";

async function post(path, data) {
  const r = await fetch(`${API}${path}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
  if (r != "Кредит успешно одобрен") {
    throw new Error(await r.text());
  }

  const body = await r.json().catch(() => ({}));

  if (!r.ok) throw new Error(body.error || "Ошибка сервера " + r.status);
  return body;
}

async function Get(path) {
  const r = await fetch(`${API}${path}`);

  if (!r.ok) {
    throw new Error(await r.text());
  }
  const body = await r.json();
  return body;
}

$("CreditBtn").onclick = async () => {
  try {
    await Get("/api/aditionaL/aditional/" + clientid);

    await post("/api/creatnewcredit/creatcredit", {
      id: clientid,
      targettake: $("datatakencredit").value,
      sumcredit: $("DataHowTakenCredit").value,
      procent: $("procent").value,
      additionalinfo: $("dataWhatTaken").value,
    });
  } catch (e) {
    if (e.status == 400) {
      $("CreditErrorDataCredit").textContent = e.message;
    }
  }
};

async function ShowInfoCreditClient() {
  const data = await fetch(`${API}/api/creatnewcredit/${clientid}`);

  if (!data.ok) {
    $("CreditErrorData").textContent =
      "Ошибка отобраения информации о кредитах";
    throw new Error("Ошибка на стороне сервера " + data.Error);
  }

  const r = await data.json();

  $("total-repaid-data").textContent = r.totalRepaidCreditCount;
  $("OvarduePayment-data").textContent = r.overdueCount;
  $("TotalCreditCount-data").textContent = r.activeCredits;
  $("total-TotalCreditAmount").textContent = r.totalCreditAmount;
}

ShowInfoCreditClient().catch((e) => console.error(e));

async function ShowAllCredit() {
  const data = await fetch(`${API}/api/AllCredit/${clientid}`);

  if (!data.ok) {
    throw new Error("Ошибка на стороне сервера " + data.Error);
  }

  const datajson = await data.json();

  const arraycredits = Array.isArray(datajson) ? datajson.filter(Boolean) : [];

  for (const item of arraycredits) {
    tr = document.createElement("tr");

    tr.classList.add("Tabledata");

    td1 = document.createElement("td");
    td2 = document.createElement("td");
    td3 = document.createElement("td");
    td4 = document.createElement("td");
    td5 = document.createElement("td");
    td6 = document.createElement("td");

    td1.textContent = item.idCredit;
    td2.textContent = item.industry;
    td3.textContent = item.creditAmount;
    td4.textContent = item.repaidAmount;
    td5.textContent = item.interestRate;
    td6.textContent = item.dateOfReceipt
      ? new Date(item.dateOfReceipt).toLocaleDateString("ru-RU")
      : "—";

    tr.append(td1);
    tr.append(td2);
    tr.append(td3);
    tr.append(td4);
    tr.append(td5);
    tr.append(td6);

    $("BodyTableAllCredit").append(tr);
  }
}

ShowAllCredit().catch((e) => console.error(e));

$("logoutBtn").onclick = () => {
  sessionStorage.removeItem("clientId");
  window.location.href = "index.html";
};
