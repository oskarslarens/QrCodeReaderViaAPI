const dataInput = document.getElementById("dataInput");
const sizeSelect = document.getElementById("sizeSelect");
const generateBtn = document.getElementById("generateBtn");

const resultSection = document.getElementById("result");
const resultLoading = document.getElementById("resultLoading");
const resultContent = document.getElementById("resultContent");
const resultError = document.getElementById("resultError");
const qrImage = document.getElementById("qrImage");
const downloadBtn = document.getElementById("downloadBtn");

const QR_API_URL = "https://api.qrserver.com/v1/create-qr-code/";

function showLoading() {
  resultSection.hidden = false;
  resultLoading.hidden = false;
  resultContent.hidden = true;
  resultError.hidden = true;
}

function showResult(imageUrl) {
  resultLoading.hidden = true;
  resultError.hidden = true;
  resultContent.hidden = false;
  qrImage.src = imageUrl;
  downloadBtn.href = imageUrl;
}

function showError(message) {
  resultLoading.hidden = true;
  resultContent.hidden = true;
  resultError.hidden = false;
  resultError.textContent = message;
}

async function generateQrCode() {
  const text = dataInput.value.trim();
  if (!text) {
    resultSection.hidden = false;
    showError("Lūdzu, ievadiet tekstu vai URL.");
    return;
  }

  const size = sizeSelect.value;
  const params = new URLSearchParams({
    data: text,
    size: `${size}x${size}`,
  });
  const imageUrl = `${QR_API_URL}?${params.toString()}`;

  showLoading();

  try {
    const response = await fetch(imageUrl);
    if (!response.ok) {
      throw new Error("API neatbildēja veiksmīgi.");
    }
    showResult(imageUrl);
  } catch (err) {
    showError("Neizdevās izveidot QR kodu. Pārbaudiet interneta savienojumu un mēģiniet vēlreiz.");
  }
}

generateBtn.addEventListener("click", generateQrCode);
dataInput.addEventListener("keydown", (event) => {
  if (event.key === "Enter" && (event.ctrlKey || event.metaKey)) {
    generateQrCode();
  }
});
