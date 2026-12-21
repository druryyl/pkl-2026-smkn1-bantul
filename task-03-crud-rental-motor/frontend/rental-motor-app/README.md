# Rental Motor App

## Instalasi

Pastikan Node.js dan npm sudah tersedia, lalu jalankan dari folder proyek:

```sh
npm install
```

## Konfigurasi API

Buat file `.env` di root proyek dan isi base URL backend ASP.NET Core:

```env
VITE_API_URL=http://localhost:5000
```

Sesuaikan URL dan port dengan alamat backend Anda. Aplikasi menambahkan endpoint `/api/motor` secara otomatis. Jika backend berjalan di root tanpa prefix, `VITE_API_URL` dapat dikosongkan.

## Menjalankan aplikasi

```sh
npm run dev
```

## CORS

Pastikan backend mengizinkan origin development Vite (umumnya `http://localhost:5173`) melalui konfigurasi CORS. Origin harus cocok dengan alamat yang ditampilkan Vite.
