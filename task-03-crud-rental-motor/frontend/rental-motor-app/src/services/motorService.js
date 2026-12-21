const API_URL = (import.meta.env.VITE_API_URL || '').replace(/\/$/, '')
const endpoint = `${API_URL}/api/motor`

export function normalizeMotor(data = {}) {
  const value = (camel, pascal) => data[camel] ?? data[pascal]
  return {
    id: value('id', 'Id'),
    noPolisi: value('noPolisi', 'NoPolisi') ?? '',
    merek: value('merek', 'Merek') ?? '',
    tipe: value('tipe', 'Tipe') ?? '',
    tahun: value('tahun', 'Tahun') ?? '',
    warna: value('warna', 'Warna') ?? '',
    tarifSewa: value('tarifSewa', 'TarifSewa') ?? 0,
    status: value('status', 'Status') ?? 'Tersedia',
    createdAt: value('createdAt', 'CreatedAt'),
  }
}

async function request(url, options) {
  let response
  try {
    response = await fetch(url, {
      ...options,
      headers: { 'Content-Type': 'application/json', ...options?.headers },
    })
  } catch {
    throw new Error('Tidak dapat terhubung ke server API.')
  }

  const text = await response.text()
  let data
  try {
    data = text ? JSON.parse(text) : null
  } catch {
    data = text
  }

  if (!response.ok) {
    const detail = typeof data === 'string' ? data : data?.message || data?.title || data?.detail
    const messages = {
      400: 'Data tidak valid. Periksa kembali isian Anda.',
      404: 'Data motor tidak ditemukan.',
      409: 'Nomor polisi sudah digunakan.',
      500: 'Terjadi kesalahan pada server.',
    }
    const error = new Error(detail || messages[response.status] || `Permintaan gagal (${response.status}).`)
    error.status = response.status
    error.data = data
    throw error
  }
  return data
}

export default {
  async getAll() {
    const result = await request(endpoint)
    const items = Array.isArray(result) ? result : result?.data ?? result?.items ?? []
    return items.map(normalizeMotor)
  },
  async getById(id) {
    return normalizeMotor(await request(`${endpoint}/${encodeURIComponent(id)}`))
  },
  create(payload) {
    return request(endpoint, { method: 'POST', body: JSON.stringify(payload) })
  },
  update(id, payload) {
    return request(`${endpoint}/${encodeURIComponent(id)}`, { method: 'PUT', body: JSON.stringify(payload) })
  },
  remove(id) {
    return request(`${endpoint}/${encodeURIComponent(id)}`, { method: 'DELETE' })
  },
}
