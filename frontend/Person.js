const API = "http://localhost:5119";
const $ = (id) => document.getElementById(id);

const clientid = sessionStorage.getItem("clientId");

if (!clientid) window.location.href = "index.html";

async function LoadDashboard() {
  const r = await fetch(`${API}/api/Dashboard/${clientid}`);

  if (!r.ok) {
    throw new Error("Ошибка " + r.Error);
  }

  const d = await r.json();

  $("avatar").textContent = d.login;
  $("HeadFullName").textContent = `Здравствуйте ${d.lastName} ${d.firstName}`;
  $("ColCredit").innerHTML = d.activeCredit;
  $("ColDolg").innerHTML = d.totalDebt;
  $("ColDoverdue").innerHTML = d.overduePaymentCount;
  $("DatePayment").innerHTML = d.nearestPaymentDate
    ? new Date(d.nearestPaymentDate).toLocaleDateString("ru-RU")
    : "—";

  $("CreditNum").textContent = `Кредит № ${d.idCredit}`;
  $("SumCredit").innerHTML = d.creditAmount;
  $("RemainingDebtsCredit").innerHTML = d.creditAmount - d.repaidAmount;
  $("PercentCredit").innerHTML = d.interestRate;
  $("IndustyText").innerHTML = d.industry;
  $("DateReturnText").innerHTML = d.dateOfReceipt
    ? new Date(d.dateOfReceipt).toLocaleDateString("ru-RU")
    : "—";
  $("creditProgressLabel").innerHTML =
    ` ${d.repaidAmount == 0 ? 0 : (d.repaidAmount / d.creditAmount) * 100}%`;
  $("creditProgressFill").style.width =
    ` ${d.repaidAmount == 0 ? 0 : (d.repaidAmount / d.creditAmount) * 100}%`;
}

LoadDashboard().catch((e) => console.error(e));

$("logoutBtn").onclick = () => {
  sessionStorage.removeItem("clientId");
  window.location.href = "index.html";
};
