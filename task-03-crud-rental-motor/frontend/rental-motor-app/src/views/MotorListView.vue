<script setup>
import { computed, onMounted, ref } from 'vue'
import motorService from '../services/motorService'
import MotorFormModal from '../components/MotorFormModal.vue'

const motors = ref([])
const loading = ref(false)
const saving = ref(false)
const deleting = ref(false)
const pageError = ref('')
const notice = ref(null)
const search = ref('')
const formOpen = ref(false)
const selectedMotor = ref(null)
const deleteTarget = ref(null)
const formError = ref('')
const rupiah = new Intl.NumberFormat('id-ID', { style: 'currency', currency: 'IDR', maximumFractionDigits: 0 })

const filteredMotors = computed(() => {
  const query = search.value.trim().toLocaleLowerCase('id-ID')
  if (!query) return motors.value
  return motors.value.filter((motor) => [motor.noPolisi, motor.merek, motor.tipe].some((value) => String(value).toLocaleLowerCase('id-ID').includes(query)))
})
const availableCount = computed(() => motors.value.filter((motor) => motor.status?.toLowerCase() === 'tersedia').length)
const rentedCount = computed(() => motors.value.filter((motor) => motor.status?.toLowerCase() === 'disewa').length)

async function loadMotors() {
  loading.value = true
  pageError.value = ''
  try {
    motors.value = await motorService.getAll()
  } catch (error) {
    pageError.value = error.message
  } finally {
    loading.value = false
  }
}

function openCreate() {
  selectedMotor.value = null
  formError.value = ''
  formOpen.value = true
}

function openEdit(motor) {
  selectedMotor.value = motor
  formError.value = ''
  formOpen.value = true
}

function closeForm() {
  if (saving.value) return
  formOpen.value = false
}

async function saveMotor(payload) {
  saving.value = true
  formError.value = ''
  try {
    if (selectedMotor.value) await motorService.update(selectedMotor.value.id, payload)
    else await motorService.create(payload)
    formOpen.value = false
    notice.value = { type: 'success', message: selectedMotor.value ? 'Data motor berhasil diperbarui.' : 'Motor berhasil ditambahkan.' }
    await loadMotors()
  } catch (error) {
    formError.value = error.message
    notice.value = { type: 'danger', message: error.message }
    const validation = error.data?.errors
    if (validation && typeof validation === 'object') formError.value = Object.entries(validation).map(([field, messages]) => `${field}: ${[].concat(messages).join(', ')}`).join(' ')
  } finally {
    saving.value = false
  }
}

function askDelete(motor) {
  deleteTarget.value = motor
}

async function confirmDelete() {
  if (!deleteTarget.value) return
  deleting.value = true
  try {
    await motorService.remove(deleteTarget.value.id)
    deleteTarget.value = null
    notice.value = { type: 'success', message: 'Motor berhasil dihapus.' }
    await loadMotors()
  } catch (error) {
    notice.value = { type: 'danger', message: error.message }
  } finally {
    deleting.value = false
  }
}

onMounted(loadMotors)
</script>

<template>
  <div class="app-shell">
    <header class="app-header">
      <div class="brand">
        <div class="brand-mark" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none">
            <circle cx="6" cy="17" r="3" /><circle cx="18" cy="17" r="3" />
            <path d="m6 17 4-7h4l4 7m-8-7-2-3H5m7 3 2 4h4m-9-4h5" />
          </svg>
        </div>
        <div>
          <p class="brand-title">Rental Motor Management</p>
          <p class="brand-subtitle">Master Data Motor · SMK Negeri 1 Bantul</p>
        </div>
      </div>
      <button v-if="!formOpen" class="btn btn-header" type="button" @click="loadMotors" :disabled="loading">
        <span class="button-icon" aria-hidden="true">▤</span> Daftar Motor
      </button>
      <button v-else class="btn btn-header" type="button" @click="closeForm">
        <span class="button-icon" aria-hidden="true">←</span> Kembali ke Daftar
      </button>
    </header>

    <main v-if="!formOpen" class="page-content">
      <section class="list-heading">
        <div>
          <div class="title-line">
            <h1>Daftar Motor</h1>
            <span class="unit-count">{{ motors.length }} Unit</span>
          </div>
          <p>Kelola inventaris kendaraan bermotor yang tersedia untuk disewakan kepada pelanggan.</p>
        </div>
        <div class="heading-actions">
          <button class="btn btn-outline-dark" type="button" @click="loadMotors" :disabled="loading">
            <span class="button-icon" aria-hidden="true">⟳</span> Muat Ulang
          </button>
          <button class="btn btn-primary" type="button" @click="openCreate">
            <span class="button-icon" aria-hidden="true">＋</span> Tambah Motor
          </button>
        </div>
      </section>

      <div v-if="notice" class="alert d-flex justify-content-between align-items-center" :class="`alert-${notice.type}`" role="alert">
        <span>{{ notice.message }}</span>
        <button class="btn-close" aria-label="Tutup notifikasi" @click="notice = null"></button>
      </div>

      <section class="search-panel" aria-label="Pencarian motor">
        <div class="search-box">
          <span aria-hidden="true">⌕</span>
          <input v-model="search" type="search" placeholder="Cari nomor polisi, merek, atau tipe..." aria-label="Cari nomor polisi, merek, atau tipe">
        </div>
        <div class="status-summary" aria-label="Ringkasan status motor">
          <span class="summary-item"><i class="status-dot available"></i>{{ availableCount }} Tersedia</span>
          <span class="summary-item"><i class="status-dot rented"></i>{{ rentedCount }} Disewa</span>
        </div>
      </section>

      <div v-if="pageError" class="alert alert-danger" role="alert">
        {{ pageError }}
        <button class="btn btn-sm btn-outline-danger ms-2" @click="loadMotors">Coba lagi</button>
      </div>
      <section v-else-if="loading" class="loading-panel" role="status">
        <span class="spinner-border text-primary" aria-hidden="true"></span>
        <p>Memuat data motor...</p>
      </section>
      <div v-else class="table-wrap">
        <div class="table-responsive">
          <table class="table motor-table align-middle mb-0">
            <thead>
              <tr><th>No.</th><th>Nomor Polisi</th><th>Merek</th><th>Tipe</th><th>Tahun</th><th>Warna</th><th>Tarif Sewa/Hari</th><th>Status</th><th class="text-end">Aksi</th></tr>
            </thead>
            <tbody>
              <tr v-for="(motor, index) in filteredMotors" :key="motor.id">
                <td>{{ index + 1 }}</td>
                <td class="plate-number">{{ motor.noPolisi }}</td>
                <td>{{ motor.merek }}</td><td>{{ motor.tipe }}</td><td>{{ motor.tahun }}</td><td>{{ motor.warna }}</td>
                <td class="text-nowrap">{{ rupiah.format(Number(motor.tarifSewa) || 0) }}</td>
                <td>
                  <span class="status-badge" :class="motor.status?.toLowerCase() === 'tersedia' ? 'is-available' : 'is-rented'">
                    <i class="status-dot"></i>{{ motor.status }}
                  </span>
                </td>
                <td>
                  <div class="row-actions">
                    <button class="action-button edit-action" type="button" @click="openEdit(motor)"><span aria-hidden="true">✎</span> Edit</button>
                    <button class="action-button delete-action" type="button" @click="askDelete(motor)"><span aria-hidden="true">▤</span> Hapus</button>
                  </div>
                </td>
              </tr>
              <tr v-if="filteredMotors.length === 0">
                <td colspan="9" class="empty-state">
                  <strong>{{ search ? 'Motor tidak ditemukan' : 'Belum ada data motor' }}</strong>
                  <span>{{ search ? 'Coba kata kunci lain.' : 'Tambahkan motor untuk mulai mengelola inventaris.' }}</span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </main>

    <main v-else class="form-page">
      <div class="form-heading">
        <button class="back-link" type="button" @click="closeForm"><span aria-hidden="true">←</span> Kembali ke Daftar Motor</button>
        <div class="title-line">
          <h1>{{ selectedMotor ? 'Edit Motor' : 'Tambah Motor' }}</h1>
          <code v-if="selectedMotor" class="plate-chip">{{ selectedMotor.noPolisi }}</code>
        </div>
        <p>{{ selectedMotor ? 'Perbarui informasi kendaraan di bawah ini. Nomor polisi tetap harus unik terhadap unit lainnya.' : 'Masukkan data kendaraan bermotor baru. Seluruh kolom wajib diisi sebelum disimpan.' }}</p>
      </div>
      <MotorFormModal
        :key="selectedMotor?.id ?? 'new'"
        :show="formOpen"
        :motor="selectedMotor"
        :saving="saving"
        :server-error="formError"
        @close="closeForm"
        @save="saveMotor"
      />
    </main>

    <div v-if="deleteTarget" class="modal d-block" tabindex="-1" role="dialog" aria-modal="true" @keydown.esc="deleteTarget = null">
      <div class="modal-dialog modal-dialog-centered"><div class="modal-content border-0 shadow">
        <div class="modal-header"><h2 class="modal-title fs-5">Hapus Motor</h2><button class="btn-close" aria-label="Tutup" :disabled="deleting" @click="deleteTarget = null"></button></div>
        <div class="modal-body"><p class="mb-0">Yakin ingin menghapus motor <strong>{{ deleteTarget.noPolisi }}</strong>? Tindakan ini tidak dapat dibatalkan.</p></div>
        <div class="modal-footer"><button class="btn btn-outline-secondary" :disabled="deleting" @click="deleteTarget = null">Batal</button><button class="btn btn-danger" :disabled="deleting" @click="confirmDelete"><span v-if="deleting" class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Hapus Motor</button></div>
      </div></div>
    </div>
    <div v-if="deleteTarget" class="modal-backdrop show"></div>
  </div>
</template>

<style scoped>
.app-shell { min-height: 100vh; background: #f5f8f8; color: #17212b; }
.app-header { min-height: 88px; padding: 16px 30px; background: #fff; border-bottom: 1px solid #d2dddd; display: flex; align-items: center; justify-content: space-between; gap: 20px; }
.brand { display: flex; align-items: center; gap: 18px; }
.brand-mark { width: 44px; height: 44px; display: grid; place-items: center; border-radius: 8px; background: #00645c; }
.brand-mark svg { width: 28px; height: 28px; stroke: #fff; stroke-width: 2; stroke-linecap: round; stroke-linejoin: round; }
.brand-title { margin: 0; color: #111827; font-size: 19px; line-height: 1.3; font-weight: 700; }
.brand-subtitle { margin: 2px 0 0; color: #4b5563; font-size: 14px; }
.btn-header { color: #00645c; background: #e4efed; border: 0; font-weight: 600; }
.button-icon { font-size: 1.15em; line-height: 1; margin-right: 5px; }
.page-content { max-width: 1600px; margin: 0 auto; padding: 40px 30px 60px; }
.list-heading { display: flex; justify-content: space-between; align-items: center; gap: 24px; margin-bottom: 28px; }
.title-line { display: flex; align-items: center; flex-wrap: wrap; gap: 12px; }
.list-heading h1, .form-heading h1 { margin: 0; color: #17212b; font-size: 34px; line-height: 1.2; font-weight: 750; letter-spacing: -.8px; }
.list-heading p, .form-heading > p { margin: 7px 0 0; color: #475569; font-size: 16px; }
.unit-count { padding: 4px 12px; border-radius: 20px; background: #e9edef; color: #24313a; font-size: 13px; font-weight: 600; }
.heading-actions { display: flex; gap: 10px; flex-shrink: 0; }
.heading-actions .btn { padding: 10px 18px; font-weight: 600; }
.btn-primary { --bs-btn-bg: #00645c; --bs-btn-border-color: #00645c; --bs-btn-hover-bg: #00554e; --bs-btn-hover-border-color: #00554e; --bs-btn-active-bg: #004b45; --bs-btn-active-border-color: #004b45; }
.btn-outline-dark { --bs-btn-color: #17212b; --bs-btn-border-color: #cbd5d5; --bs-btn-hover-bg: #edf2f2; --bs-btn-hover-color: #17212b; --bs-btn-hover-border-color: #bccaca; }
.search-panel { min-height: 84px; padding: 18px 20px; margin-bottom: 28px; border: 1px solid #cbd5d5; border-radius: 7px; background: #fff; display: flex; align-items: center; justify-content: space-between; gap: 20px; }
.search-box { width: min(540px, 100%); height: 46px; display: flex; align-items: center; gap: 12px; padding: 0 15px; border: 1px solid #cbd5d5; border-radius: 7px; color: #334155; }
.search-box > span { font-size: 25px; line-height: 1; transform: rotate(-20deg); }
.search-box input { width: 100%; border: 0; outline: 0; color: #17212b; background: transparent; font-size: 15px; }
.search-box input::placeholder { color: #64748b; opacity: 1; }
.status-summary { display: flex; align-items: center; gap: 22px; white-space: nowrap; color: #475569; font-size: 14px; }
.summary-item { display: inline-flex; align-items: center; gap: 7px; }
.status-dot { display: inline-block; width: 9px; height: 9px; border-radius: 50%; background: #16834a; flex: 0 0 auto; }
.status-dot.rented, .is-rented .status-dot { background: #b9570a; }
.table-wrap { overflow: hidden; border: 1px solid #cbd5d5; border-radius: 7px; background: #fff; }
.motor-table { min-width: 1050px; }
.motor-table thead th { padding: 14px 18px; color: #334155; background: #f0f3f3; font-size: 13px; font-weight: 600; white-space: nowrap; border-bottom: 1px solid #cbd5d5; }
.motor-table tbody td { height: 63px; padding: 13px 18px; color: #111827; font-size: 15px; border-color: #d3dddd; }
.motor-table tbody tr:last-child td { border-bottom: 0; }
.plate-number { font-family: var(--mono); font-weight: 700; white-space: nowrap; }
.status-badge { display: inline-flex; align-items: center; gap: 7px; padding: 4px 12px; border-radius: 20px; font-size: 13px; font-weight: 600; white-space: nowrap; }
.status-badge .status-dot { width: 8px; height: 8px; }
.is-available { color: #17613d; background: #dcf8e9; }
.is-rented { color: #8a410b; background: #fff0c2; }
.is-rented .status-dot { background: #b9570a; }
.row-actions { display: flex; justify-content: flex-end; gap: 18px; white-space: nowrap; }
.action-button { padding: 2px 0; border: 0; background: transparent; font-size: 14px; font-weight: 600; }
.edit-action { color: #00645c; }
.delete-action { color: #c82424; }
.action-button span { margin-right: 5px; font-size: 16px; }
.empty-state { padding: 42px 12px !important; text-align: center; }
.empty-state strong, .empty-state span { display: block; }
.empty-state span { margin-top: 5px; color: #64748b; font-size: 14px; }
.loading-panel { display: grid; justify-items: center; gap: 12px; padding: 48px; color: #64748b; }
.loading-panel p { margin: 0; }
.form-page { max-width: 800px; margin: 0 auto; padding: 10px 24px 48px; }
.form-heading { margin: 0 0 28px; }
.back-link { display: inline-flex; align-items: center; gap: 9px; margin: 0 0 22px; padding: 0; border: 0; background: transparent; color: #334155; font-size: 14px; font-weight: 500; }
.back-link span { font-size: 21px; line-height: 1; }
.plate-chip { padding: 4px 10px; border-radius: 6px; background: #e9edef; font-size: 14px; font-weight: 600; }
.modal { z-index: 1060; }
.modal-backdrop { z-index: 1055; }
.alert { margin-bottom: 20px; }

@media (max-width: 760px) {
  .app-header { min-height: 76px; padding: 12px 16px; }
  .brand { gap: 11px; }
  .brand-mark { width: 40px; height: 40px; }
  .brand-title { font-size: 16px; }
  .brand-subtitle { font-size: 12px; }
  .btn-header { font-size: 12px; padding: 7px 9px; }
  .page-content { padding: 28px 16px 40px; }
  .list-heading { align-items: flex-start; flex-direction: column; margin-bottom: 20px; }
  .list-heading h1, .form-heading h1 { font-size: 29px; }
  .heading-actions { width: 100%; }
  .heading-actions .btn { flex: 1; padding: 9px 10px; font-size: 13px; }
  .search-panel { align-items: stretch; flex-direction: column; padding: 14px; margin-bottom: 20px; }
  .search-box { width: 100%; }
  .status-summary { justify-content: flex-end; }
  .form-page { padding: 0 16px 36px; }
}
</style>
