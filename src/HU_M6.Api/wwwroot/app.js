let token = localStorage.getItem("hu_m6_token") || "";

const $ = (id) => document.getElementById(id);

function headersJson() {
  return {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {})
  };
}

function headersAuth() {
  return token ? { Authorization: `Bearer ${token}` } : {};
}

async function api(path, options = {}) {
  const response = await fetch(path, {
    ...options,
    headers: {
      ...(options.headers || {})
    }
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || response.statusText);
  }

  const contentType = response.headers.get("content-type") || "";
  if (contentType.includes("application/json")) {
    return await response.json();
  }

  return response;
}

function renderList(containerId, items, renderItem) {
  const container = $(containerId);
  container.innerHTML = items.map(renderItem).join("");
}

$("loginBtn").addEventListener("click", async () => {
  try {
    const result = await api("/api/auth/login", {
      method: "POST",
      headers: headersJson(),
      body: JSON.stringify({
        userName: $("userName").value,
        password: $("password").value
      })
    });

    token = result.accessToken;
    localStorage.setItem("hu_m6_token", token);
    $("loginStatus").textContent = `Logged in as ${result.userName}`;
  } catch (error) {
    $("loginStatus").textContent = "Login failed: " + error.message;
  }
});

$("loadProductsBtn").addEventListener("click", async () => {
  try {
    const items = await api("/api/products", { headers: headersAuth() });
    renderList("productsList", items, (p) => `
      <div class="item">
        <strong>${p.name}</strong> - ${p.description}<br />
        Price: ${p.price} | Stock: ${p.stock} | ID: ${p.id}
      </div>
    `);
  } catch (error) {
    $("productsList").innerHTML = `<div class="item">Error: ${error.message}</div>`;
  }
});

$("createProductBtn").addEventListener("click", async () => {
  try {
    await api("/api/products", {
      method: "POST",
      headers: headersJson(),
      body: JSON.stringify({
        name: $("productName").value,
        description: $("productDescription").value,
        price: Number($("productPrice").value),
        stock: Number($("productStock").value)
      })
    });
    $("loadProductsBtn").click();
  } catch (error) {
    alert(error.message);
  }
});

$("loadClientsBtn").addEventListener("click", async () => {
  try {
    const items = await api("/api/clients", { headers: headersAuth() });
    renderList("clientsList", items, (c) => `
      <div class="item">
        <strong>${c.fullName}</strong> - ${c.email}<br />
        Document: ${c.documentNumber} | Phone: ${c.phone} | ID: ${c.id}
      </div>
    `);
  } catch (error) {
    $("clientsList").innerHTML = `<div class="item">Error: ${error.message}</div>`;
  }
});

$("createClientBtn").addEventListener("click", async () => {
  try {
    await api("/api/clients", {
      method: "POST",
      headers: headersJson(),
      body: JSON.stringify({
        fullName: $("clientFullName").value,
        email: $("clientEmail").value,
        phone: $("clientPhone").value,
        documentNumber: $("clientDocumentNumber").value
      })
    });
    $("loadClientsBtn").click();
  } catch (error) {
    alert(error.message);
  }
});

$("loadSalesBtn").addEventListener("click", async () => {
  try {
    const items = await api("/api/sales", { headers: headersAuth() });
    renderList("salesList", items, (s) => `
      <div class="item">
        <strong>Sale #${s.id}</strong> - ${s.clientName}<br />
        Date: ${new Date(s.saleDate).toLocaleString()} | Total: ${s.total}
      </div>
    `);
  } catch (error) {
    $("salesList").innerHTML = `<div class="item">Error: ${error.message}</div>`;
  }
});

$("createSaleBtn").addEventListener("click", async () => {
  try {
    await api("/api/sales", {
      method: "POST",
      headers: headersJson(),
      body: JSON.stringify({
        clientId: Number($("saleClientId").value),
        items: [
          {
            productId: Number($("saleProductId").value),
            quantity: Number($("saleQuantity").value)
          }
        ]
      })
    });
    $("loadSalesBtn").click();
  } catch (error) {
    alert(error.message);
  }
});

$("importBtn").addEventListener("click", async () => {
  try {
    const file = $("excelFile").files[0];
    if (!file) {
      $("importStatus").textContent = "Choose an Excel file first.";
      return;
    }

    const formData = new FormData();
    formData.append("file", file);

    const response = await fetch("/api/imports/excel", {
      method: "POST",
      headers: headersAuth(),
      body: formData
    });

    if (!response.ok) {
      throw new Error(await response.text());
    }

    const result = await response.json();
    $("importStatus").textContent = `Imported products: ${result.importedProducts}, clients: ${result.importedClients}, sales: ${result.importedSales}, errors: ${result.errorCount}`;
  } catch (error) {
    $("importStatus").textContent = "Import failed: " + error.message;
  }
});

$("downloadReportBtn").addEventListener("click", async () => {
  try {
    const response = await fetch("/api/reports/sales/pdf", {
      headers: headersAuth()
    });

    if (!response.ok) {
      throw new Error(await response.text());
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "sales-report.pdf";
    link.click();
    URL.revokeObjectURL(url);
  } catch (error) {
    alert(error.message);
  }
});
