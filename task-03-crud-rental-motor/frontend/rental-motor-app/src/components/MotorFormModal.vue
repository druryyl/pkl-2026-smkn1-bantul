<script setup>
import { computed, nextTick, reactive, ref, watch } from 'vue'
import motorService from '../services/motorService'

const props = defineProps({
  show: Boolean,
  motor: { type: Object, default: null },
  saving: Boolean,
  serverError: { type: String, default: '' },
})
const emit = defineEmits(['close', 'save'])
const form = reactive({ noPolisi: '', merek: '', tipe: '', tahun: '', warna: '', tarifSewa: '', status: 'Tersedia' })
const errors = ref({})
const detailsLoading = ref(false)
const detailError = ref('')
const formTitle = computed(() => props.motor ? 'Edit Motor' : 'Tambah Motor')
const rupiahInteger = new Intl.NumberFormat('id-ID', { maximumFractionDigits: 0 })
let loadSequence = 0

async function initializeForm() {
  const sequence = ++loadSequence
  if (!props.show) return

  errors.value = {}
  detailError.value = ''
  detailsLoading.value = Boolean(props.motor)
  let motor = {}
  if (props.motor) {
    try {
      motor = await motorService.getById(props.motor.id)
    } catch (error) {
      if (sequence === loadSequence) detailError.value = error.message
      return
    } finally {
      if (sequence === loadSequence) detailsLoading.value = false
    }
  }
  if (sequence !== loadSequence) return

  Object.assign(form, {
    noPolisi: motor.noPolisi ?? '',
    merek: motor.merek ?? '',
    tipe: motor.tipe ?? '',
    tahun: motor.tahun ?? '',
    warna: motor.warna ?? '',
    tarifSewa: motor.tarifSewa ?? '',
    status: motor.status ?? 'Tersedia',
  })
  await nextTick()
  document.getElementById('noPolisi')?.focus()
}

watch(() => [props.show, props.motor], initializeForm, { immediate: true })

function updateTextField(field, event) {
  const input = event.target
  const cursor = input.selectionStart ?? input.value.length
  const cleanValue = input.value.replace(/\p{N}/gu, '')
  const cleanCursor = input.value.slice(0, cursor).replace(/\p{N}/gu, '').length
  form[field] = cleanValue
  input.value = cleanValue
  input.setSelectionRange(cleanCursor, cleanCursor)
}

function validate() {
  errors.value = {}
  const required = ['noPolisi', 'merek', 'tipe', 'tahun', 'warna', 'tarifSewa', 'status']
  required.forEach((key) => {
    if (String(form[key]).trim() === '') errors.value[key] = 'Field ini wajib diisi.'
  })
  if (form.noPolisi.trim().length > 15) errors.value.noPolisi = 'Maksimal 15 karakter.'
  if (form.merek.length > 50) errors.value.merek = 'Maksimal 50 karakter.'
  if (form.tipe.length > 50) errors.value.tipe = 'Maksimal 50 karakter.'
  if (form.warna.length > 30) errors.value.warna = 'Maksimal 30 karakter.'
  if (form.merek.trim() && !/\p{L}/u.test(form.merek)) errors.value.merek = 'Merek harus mengandung huruf.'
  if (form.warna.trim() && !/\p{L}/u.test(form.warna)) errors.value.warna = 'Warna harus mengandung huruf.'
  if (form.tarifSewa !== '' && (!Number.isFinite(Number(form.tarifSewa)) || Number(form.tarifSewa) <= 0)) errors.value.tarifSewa = 'Tarif harus lebih dari Rp 0.'
  if (form.tahun !== '' && !Number.isInteger(Number(form.tahun))) errors.value.tahun = 'Tahun harus berupa angka bulat.'
  return Object.keys(errors.value).length === 0
}

function formatTarif(value) {
  if (value === '' || value === null || value === undefined) return ''
  const [integer, decimal] = String(value).split('.')
  const formattedInteger = rupiahInteger.format(Number(integer) || 0)
  return decimal === undefined ? formattedInteger : `${formattedInteger},${decimal}`
}

function updateTarif(event) {
  const input = event.target
  const rawValue = input.value
  const cursor = input.selectionStart ?? rawValue.length
  const digitsBeforeCursor = (rawValue.slice(0, cursor).match(/\d/g) || []).length
  const decimalIndex = rawValue.lastIndexOf(',')
  const integerPart = decimalIndex === -1 ? rawValue : rawValue.slice(0, decimalIndex)
  let integerDigits = integerPart.replace(/\D/g, '').replace(/^0+(?=\d)/, '')
  const decimalPart = decimalIndex === -1 ? undefined : rawValue.slice(decimalIndex + 1).replace(/\D/g, '').slice(0, 2)

  if (!integerDigits && (decimalPart !== undefined || rawValue)) integerDigits = '0'
  form.tarifSewa = integerDigits
    ? decimalPart === undefined ? integerDigits : `${integerDigits}.${decimalPart}`
    : ''

  const formatted = formatTarif(form.tarifSewa)
  input.value = formatted
  let nextCursor = 0
  let digitsSeen = 0
  while (nextCursor < formatted.length && digitsSeen < digitsBeforeCursor) {
    if (/\d/.test(formatted[nextCursor])) digitsSeen += 1
    nextCursor += 1
  }
  input.setSelectionRange(nextCursor, nextCursor)
}

function submit() {
  if (detailsLoading.value || detailError.value || !validate()) return
  emit('save', {
    noPolisi: form.noPolisi.trim().toUpperCase(),
    merek: form.merek.trim(),
    tipe: form.tipe.trim(),
    tahun: Number(form.tahun),
    warna: form.warna.trim(),
    tarifSewa: Number(form.tarifSewa),
    status: form.status,
  })
}
</script>

<template>
  <section class="form-card">
    <h2 class="visually-hidden">{{ formTitle }}</h2>
    <div v-if="serverError" class="alert alert-danger" role="alert">{{ serverError }}</div>
    <div v-if="detailsLoading" class="form-loading" role="status">
      <span class="spinner-border text-primary" aria-hidden="true"></span>
      <span>Memuat detail motor...</span>
    </div>
    <div v-else-if="detailError" class="alert alert-danger" role="alert">
      <p class="mb-2">Detail motor gagal dimuat: {{ detailError }}</p>
      <button class="btn btn-sm btn-outline-danger" type="button" @click="initializeForm">Coba lagi</button>
    </div>
    <form v-else @submit.prevent="submit">
      <div class="form-grid">
        <div class="field-group field-full">
          <label for="noPolisi" class="form-label">Nomor Polisi <span>*</span></label>
          <input id="noPolisi" v-model="form.noPolisi" class="form-control plate-input" maxlength="15" placeholder="Contoh: AB 6789 MN" required>
          <small>Maksimal 15 karakter dan tidak boleh duplikat dengan unit yang sudah ada.</small>
          <div v-if="errors.noPolisi" class="invalid-feedback d-block">{{ errors.noPolisi }}</div>
        </div>

        <div class="field-group">
          <label for="merek" class="form-label">Merek <span>*</span></label>
          <input id="merek" :value="form.merek" class="form-control" maxlength="50" placeholder="Contoh: Honda" required @input="updateTextField('merek', $event)">
          <div v-if="errors.merek" class="invalid-feedback d-block">{{ errors.merek }}</div>
        </div>
        <div class="field-group">
          <label for="tipe" class="form-label">Tipe <span>*</span></label>
          <input id="tipe" v-model="form.tipe" class="form-control" maxlength="50" placeholder="Contoh: PCX 160" required>
          <div v-if="errors.tipe" class="invalid-feedback d-block">{{ errors.tipe }}</div>
        </div>

        <div class="field-group">
          <label for="tahun" class="form-label">Tahun Produksi <span>*</span></label>
          <input id="tahun" v-model="form.tahun" type="number" step="1" class="form-control" placeholder="Contoh: 2024" required>
          <div v-if="errors.tahun" class="invalid-feedback d-block">{{ errors.tahun }}</div>
        </div>
        <div class="field-group">
          <label for="warna" class="form-label">Warna <span>*</span></label>
          <input id="warna" :value="form.warna" class="form-control" maxlength="30" placeholder="Contoh: Hitam" required @input="updateTextField('warna', $event)">
          <div v-if="errors.warna" class="invalid-feedback d-block">{{ errors.warna }}</div>
        </div>

        <div class="field-group">
          <label for="tarifSewa" class="form-label">Tarif Sewa per Hari (Rp) <span>*</span></label>
          <input id="tarifSewa" :value="formatTarif(form.tarifSewa)" type="text" inputmode="decimal" class="form-control" placeholder="Contoh: 120.000" autocomplete="off" required @input="updateTarif">
          <small>Harus lebih besar dari Rp 0.</small>
          <div v-if="errors.tarifSewa" class="invalid-feedback d-block">{{ errors.tarifSewa }}</div>
        </div>
        <div class="field-group">
          <label for="status" class="form-label">Status Ketersediaan <span>*</span></label>
          <select id="status" v-model="form.status" class="form-select" required>
            <option value="Tersedia">Tersedia</option>
            <option value="Disewa">Disewa</option>
          </select>
          <small>{{ props.motor ? 'Pilih Tersedia atau Disewa sesuai kondisi unit.' : 'Default status unit baru adalah Tersedia.' }}</small>
          <div v-if="errors.status" class="invalid-feedback d-block">{{ errors.status }}</div>
        </div>
      </div>

      <div class="form-actions">
        <button class="btn btn-outline-dark" type="button" :disabled="saving" @click="emit('close')">Batal</button>
        <button class="btn btn-primary" type="submit" :disabled="saving">
          <span v-if="saving" class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>
          <span v-else class="button-icon" aria-hidden="true">▣</span>
          {{ props.motor ? 'Perbarui Data' : 'Simpan Motor' }}
        </button>
      </div>
    </form>
  </section>
</template>

<style scoped>
.form-card { padding: 30px; border: 1px solid #cbd5d5; border-radius: 15px; background: #fff; }
.form-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 20px 18px; }
.field-group { min-width: 0; }
.field-full { grid-column: 1 / -1; }
.field-group .form-label { margin-bottom: 7px; color: #17212b; font-size: 14px; font-weight: 600; }
.form-label span { color: #c62828; }
.field-group .form-control, .field-group .form-select { min-height: 46px; padding: 9px 14px; border-color: #cbd5d5; border-radius: 8px; color: #17212b; font-size: 15px; }
.field-group .form-control:focus, .field-group .form-select:focus { border-color: #00796f; box-shadow: 0 0 0 .2rem rgba(0, 100, 92, .13); }
.field-group .plate-input { font-family: var(--mono); }
.field-group small { display: block; margin-top: 6px; color: #64748b; font-size: 13px; line-height: 1.4; }
.form-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 26px; padding-top: 20px; border-top: 1px solid #cbd5d5; }
.form-actions .btn { min-height: 44px; padding: 9px 18px; font-weight: 600; }
.btn-primary { --bs-btn-bg: #00645c; --bs-btn-border-color: #00645c; --bs-btn-hover-bg: #00554e; --bs-btn-hover-border-color: #00554e; --bs-btn-active-bg: #004b45; --bs-btn-active-border-color: #004b45; }
.btn-outline-dark { --bs-btn-color: #17212b; --bs-btn-border-color: #cbd5d5; --bs-btn-hover-bg: #edf2f2; --bs-btn-hover-color: #17212b; --bs-btn-hover-border-color: #bccaca; }
.button-icon { font-size: 1.15em; line-height: 1; margin-right: 5px; }
.form-loading { display: flex; align-items: center; justify-content: center; gap: 12px; min-height: 280px; color: #64748b; }
.form-card :deep(.alert) { margin-bottom: 0; }

@media (max-width: 600px) {
  .form-card { padding: 20px 16px; }
  .form-grid { grid-template-columns: 1fr; gap: 16px; }
  .field-full { grid-column: auto; }
  .form-actions .btn { flex: 1; padding-inline: 8px; }
}
</style>
