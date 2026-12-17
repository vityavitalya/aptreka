let cachedMedicines = [];

document.addEventListener('DOMContentLoaded', () => {
  setupTabs();
  document.getElementById('dash-search').addEventListener('input', loadBatches);
  document.getElementById('dash-status').addEventListener('change', loadBatches);
  document.getElementById('med-search').addEventListener('input', loadMedicines);
  refreshAll();
});

function setupTabs() {
  document.querySelectorAll('.tab-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
      document.querySelectorAll('.tab-content').forEach(c => c.classList.add('hidden'));
      btn.classList.add('active');
      document.getElementById('tab-' + btn.dataset.tab).classList.remove('hidden');
    });
  });
}

async function refreshAll() {
  await Promise.all([loadSummary(), loadMedicines(), loadBatches()]);
}

async function loadSummary() {
  const res = await fetch('/api/reports/summary');
  const s = await res.json();

  document.getElementById('kpi-cards').innerHTML = `
    <div class="kpi-card"><div class="label">Наименований</div><div class="value">${s.totalMedicines}</div></div>
    <div class="kpi-card"><div class="label">Остаток упаковок</div><div class="value">${s.totalUnits}</div></div>
    <div class="kpi-card"><div class="label">Стоимость склада</div><div class="value">${s.totalValue.toFixed(2)} ₽</div></div>
    <div class="kpi-card warn"><div class="label">Истекает ≤ 30 дн.</div><div class="value">${s.expiringCount}</div></div>
    <div class="kpi-card danger"><div class="label">Просрочено партий</div><div class="value">${s.expiredCount}</div></div>
  `;

  document.getElementById('report-summary-text').innerHTML =
    `Всего партий на учете: <strong>${s.totalBatches}</strong> | Общий остаток: <strong>${s.totalUnits} уп.</strong> | ` +
    `Балансовая стоимость: <strong>${s.totalValue.toFixed(2)} руб.</strong> | Подлежит списанию (просрочка): <strong>${s.expiredCount} парт. (${s.expiredValue.toFixed(2)} руб.)</strong>`;
}

async function loadMedicines() {
  const search = document.getElementById('med-search').value;
  const res = await fetch('/api/medicines?search=' + encodeURIComponent(search));
  cachedMedicines = await res.json();

  const tbody = document.getElementById('medicines-body');
  tbody.innerHTML = cachedMedicines.map(m => `
    <tr>
      <td>${m.id}</td>
      <td><strong>${m.name}</strong></td>
      <td>${m.form}${m.dosage ? ', ' + m.dosage : ''}</td>
      <td>${m.manufacturer || '—'}</td>
      <td>${m.price.toFixed(2)} ₽</td>
      <td>${m.totalStock} уп. (${m.batchesCount} парт.)</td>
      <td>
        <button class="btn btn-sm" onclick="openArrivalModal(${m.id})">+ Приход</button>
        <button class="btn btn-sm" onclick="editMedicine(${m.id})">Изм.</button>
        <button class="btn btn-sm btn-danger" onclick="deleteMedicine(${m.id})">Удалить</button>
      </td>
    </tr>
  `).join('');
}

async function loadBatches() {
  const search = document.getElementById('dash-search').value;
  const status = document.getElementById('dash-status').value;
  const params = new URLSearchParams({ search, status });

  const res = await fetch('/api/batches?' + params.toString());
  const batches = await res.json();

  document.getElementById('dash-batches-body').innerHTML = batches.map(b => `
    <tr>
      <td><strong>${b.medicineName}</strong><br><small style="color:#64748b">${b.form} ${b.dosage}</small></td>
      <td>${b.batchNumber}</td>
      <td>${b.quantity} уп.</td>
      <td>${b.price.toFixed(2)} ₽</td>
      <td>${b.expiryDate} (${b.daysLeft} дн.)</td>
      <td><span class="badge badge-${b.statusCode}">${b.statusLabel}</span></td>
      <td>
        ${b.statusCode !== 'expired'
          ? `<button class="btn btn-sm btn-primary" onclick="openSellModal(${b.id}, '${b.medicineName}', '${b.batchNumber}', ${b.quantity})">Отпуск</button>`
          : `<button class="btn btn-sm btn-danger" onclick="writeOffBatch(${b.id})">Списать</button>`}
      </td>
    </tr>
  `).join('');

  // Заполняем также вкладку «Журнал партий» и «Отчеты» актуальным списком
  const allRes = await fetch('/api/batches');
  const allBatches = await allRes.json();

  document.getElementById('all-batches-body').innerHTML = allBatches.map(b => `
    <tr>
      <td><strong>${b.batchNumber}</strong></td>
      <td>${b.medicineName} (${b.form} ${b.dosage})</td>
      <td>${b.arrivalDate}</td>
      <td>${b.expiryDate}</td>
      <td>${b.quantity}</td>
      <td>${b.totalCost.toFixed(2)} ₽</td>
      <td><span class="badge badge-${b.statusCode}">${b.statusLabel}</span></td>
    </tr>
  `).join('');

  document.getElementById('report-body').innerHTML = allBatches.map(b => `
    <tr>
      <td>${b.medicineName} (${b.form} ${b.dosage})</td>
      <td>${b.batchNumber}</td>
      <td>${b.quantity} уп.</td>
      <td>${b.price.toFixed(2)} ₽</td>
      <td>${b.totalCost.toFixed(2)} ₽</td>
      <td>${b.expiryDate} (${b.daysLeft} дн.)</td>
      <td><span class="badge badge-${b.statusCode}">${b.statusLabel}</span></td>
    </tr>
  `).join('');
}

function closeModal(id) {
  document.getElementById(id).classList.add('hidden');
}

function openMedicineModal() {
  document.getElementById('med-modal-title').textContent = 'Новый препарат';
  document.getElementById('med-id').value = '';
  document.getElementById('med-name').value = '';
  document.getElementById('med-dosage').value = '';
  document.getElementById('med-manufacturer').value = '';
  document.getElementById('med-price').value = '';
  document.getElementById('med-error').textContent = '';
  document.getElementById('modal-medicine').classList.remove('hidden');
}

function editMedicine(id) {
  const m = cachedMedicines.find(x => x.id === id);
  if (!m) return;
  document.getElementById('med-modal-title').textContent = 'Редактирование препарата';
  document.getElementById('med-id').value = m.id;
  document.getElementById('med-name').value = m.name;
  document.getElementById('med-form').value = m.form;
  document.getElementById('med-dosage').value = m.dosage;
  document.getElementById('med-manufacturer').value = m.manufacturer;
  document.getElementById('med-price').value = m.price;
  document.getElementById('med-error').textContent = '';
  document.getElementById('modal-medicine').classList.remove('hidden');
}

async function saveMedicine() {
  const id = document.getElementById('med-id').value;
  const payload = {
    name: document.getElementById('med-name').value.trim(),
    form: document.getElementById('med-form').value,
    dosage: document.getElementById('med-dosage').value.trim(),
    manufacturer: document.getElementById('med-manufacturer').value.trim(),
    price: parseFloat(document.getElementById('med-price').value)
  };

  if (!payload.name || isNaN(payload.price) || payload.price <= 0) {
    document.getElementById('med-error').textContent = 'Заполните наименование и корректную цену (> 0)';
    return;
  }

  const res = await fetch(id ? `/api/medicines/${id}` : '/api/medicines', {
    method: id ? 'PUT' : 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });

  if (!res.ok) {
    document.getElementById('med-error').textContent = 'Ошибка сохранения препарата';
    return;
  }

  closeModal('modal-medicine');
  await refreshAll();
}

async function deleteMedicine(id) {
  if (!confirm('Удалить выбранный препарат из справочника?')) return;
  const res = await fetch(`/api/medicines/${id}`, { method: 'DELETE' });
  if (!res.ok) {
    const err = await res.json();
    alert(err.message || 'Ошибка удаления');
    return;
  }
  await refreshAll();
}

function openArrivalModal(preselectMedId) {
  const select = document.getElementById('arr-medicine');
  select.innerHTML = cachedMedicines.map(m =>
    `<option value="${m.id}">${m.name} (${m.form} ${m.dosage})</option>`
  ).join('');
  if (preselectMedId) select.value = preselectMedId;

  document.getElementById('arr-number').value = '';
  document.getElementById('arr-qty').value = 25;
  const nextYear = new Date();
  nextYear.setFullYear(nextYear.getFullYear() + 1);
  document.getElementById('arr-expiry').value = nextYear.toISOString().split('T')[0];
  document.getElementById('arr-error').textContent = '';
  document.getElementById('modal-arrival').classList.remove('hidden');
}

async function saveArrival() {
  const payload = {
    medicineId: parseInt(document.getElementById('arr-medicine').value, 10),
    batchNumber: document.getElementById('arr-number').value.trim(),
    quantity: parseInt(document.getElementById('arr-qty').value, 10),
    expiryDate: document.getElementById('arr-expiry').value
  };

  if (!payload.batchNumber || isNaN(payload.quantity) || payload.quantity <= 0 || !payload.expiryDate) {
    document.getElementById('arr-error').textContent = 'Заполните серию, количество (> 0) и срок годности';
    return;
  }

  const res = await fetch('/api/batches', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });

  if (!res.ok) {
    document.getElementById('arr-error').textContent = 'Ошибка при регистрации партии';
    return;
  }

  closeModal('modal-arrival');
  await refreshAll();
}

function openSellModal(batchId, medName, batchNum, maxQty) {
  document.getElementById('sell-batch-id').value = batchId;
  document.getElementById('sell-info').innerHTML =
    `Препарат: <strong>${medName}</strong> (партия <strong>${batchNum}</strong>)<br>Доступный остаток: <strong>${maxQty} уп.</strong>`;
  const qtyInput = document.getElementById('sell-qty');
  qtyInput.value = 1;
  qtyInput.max = maxQty;
  document.getElementById('sell-error').textContent = '';
  document.getElementById('modal-sell').classList.remove('hidden');
}

async function confirmSell() {
  const batchId = document.getElementById('sell-batch-id').value;
  const quantity = parseInt(document.getElementById('sell-qty').value, 10);

  const res = await fetch(`/api/batches/${batchId}/sell`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ quantity })
  });

  if (!res.ok) {
    const err = await res.json();
    document.getElementById('sell-error').textContent = err.message || 'Ошибка отпуска';
    return;
  }

  closeModal('modal-sell');
  await refreshAll();
}

async function writeOffBatch(batchId) {
  if (!confirm('Списать просроченную партию со склада?')) return;
  const res = await fetch(`/api/batches/${batchId}`, { method: 'DELETE' });
  if (res.ok) {
    await refreshAll();
  }
}
